using System;
using System.Diagnostics;
using HarmonyLib;
using Unity.Profiling;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace CouchCoop
{
    /// <summary>
    /// Split screen runs three copies of Unity on one machine (P1, P2 and the dedicated server).
    ///
    /// Frame pacing: every frame, Manager.Update drops a window WITHOUT focus to 30 fps (V-Sync off, target 30)
    /// and the focused one follows V-Sync (120 fps on a 120 Hz TV). In split screen one window never has the
    /// focus, so that player always played at 30 fps with 2 queued frames: ~100 ms of extra input lag.
    /// Right after Manager.Update we give both windows the same pacing: V-Sync off, capped at
    /// <see cref="Settings.FpsLimit"/> (60), 1 queued frame (lowest latency). Windows are composited by macOS
    /// (not exclusive full screen), so there is no tearing without V-Sync.
    ///
    /// Freeze log: frames longer than 250 ms are logged with a timestamp (to match P1, P2 and the server logs)
    /// and the garbage collections they contain, plus a summary every minute ([perf] lines). The summary also says
    /// where a frame goes (main thread and render thread, from Unity's release counters) and the memory in use,
    /// to see what limits the frame rate and to spot memory growing over a long session.
    /// </summary>
    internal static class Perf
    {
        private const float HitchSeconds = 0.25f;

        private static float _summaryAt = -1f, _worst;
        private static int _frames, _slow, _hitches, _gc0, _gc2;
        private static int _lastGc0 = -1, _lastGc2 = -1;
        private static bool _loggedCap;

        private static string Now => DateTime.Now.ToString("HH:mm:ss.f");

        // Stuck garbage collector: the game uses Unity's incremental GC (a few ms per frame). In a long session it
        // once stopped finishing cycles: no collection for 3 hours, managed heap 350 MB -> 6.7 GB in P1. When no cycle
        // completes for a while and the heap keeps growing, one full collection is forced (a short pause while the heap
        // is still small, instead of the machine swapping later).
        private const float GcStuckSeconds = 180f;
        private const long GcStuckGrowth = 512L << 20;
        private static float _lastCycleAt = -1f, _gcCheckAt;
        private static long _heapAfterCycle = -1;

        private static void WatchGc(float now)
        {
            long heap = GC.GetTotalMemory(false);
            if (_heapAfterCycle < 0) { _heapAfterCycle = heap; return; }
            if (now - _lastCycleAt < GcStuckSeconds || heap - _heapAfterCycle < GcStuckGrowth) return;
            var sw = Stopwatch.StartNew();
            GC.Collect();
            Debug.Log($"{CouchCoopMod.Tag} [perf] {Now} forced GC: no collection for {now - _lastCycleAt:0} s, heap {heap >> 20} MB -> {GC.GetTotalMemory(false) >> 20} MB in {sw.ElapsedMilliseconds} ms");
            _lastCycleAt = now;
            _heapAfterCycle = -1;
        }

        private static ProfilerRecorder _main, _render;
        private static double _mainSum, _renderSum;
        private static int _timed;

        private static void StartRecorders()
        {
            if (_main.Valid || _timed < 0) return;
            try
            {
                _main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Main Thread Frame Time");
                _render = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Render Thread Frame Time");
            }
            catch (Exception e) { _timed = -1; Debug.LogWarning($"{CouchCoopMod.Tag} [perf] frame timing unavailable: {e.Message}"); }
        }

        private static void SampleRecorders()
        {
            if (_timed < 0 || !_main.Valid) return;
            _mainSum += _main.LastValue;
            _renderSum += _render.Valid ? _render.LastValue : 0;
            _timed++;
        }

        /// <summary>" main 12.3 render 4.5 ms": average per frame since the last summary.</summary>
        private static string Breakdown()
        {
            if (_timed <= 0) return "";
            string r = $" | main {_mainSum / _timed / 1e6:0.0} render {_renderSum / _timed / 1e6:0.0} ms";
            _mainSum = _renderSum = 0;
            _timed = 0;
            return r;
        }

        private static string Memory()
        {
            try { return $" | mem {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20} MB, mono {GC.GetTotalMemory(false) >> 20} MB"; }
            catch { return ""; }
        }

        public static void Tick()
        {
            if (!Duo.Active) return;
            float dt = Time.unscaledDeltaTime, now = Time.unscaledTime;
            StartRecorders();
            SampleRecorders();

            int g0 = SafeGc(0), g2 = SafeGc(2);
            if (_lastGc0 < 0) { _lastGc0 = g0; _lastGc2 = g2; }
            int dg0 = g0 - _lastGc0, dg2 = g2 - _lastGc2;
            _lastGc0 = g0; _lastGc2 = g2;
            _gc0 += dg0; _gc2 += dg2;
            if (dg0 > 0 || _lastCycleAt < 0f) { _lastCycleAt = now; _heapAfterCycle = -1; }
            // In game only: loading is when Mono's GC is fragile under Wine, leave it alone there.
            if (now >= _gcCheckAt && !AspectFill.UseUiSize(null)) { _gcCheckAt = now + 5f; WatchGc(now); }

            _frames++;
            if (dt > 0.05f) _slow++;
            if (dt > _worst) _worst = dt;
            if (dt > HitchSeconds && Time.frameCount > 10)
            {
                _hitches++;
                Debug.Log($"{CouchCoopMod.Tag} [perf] {Now} freeze {dt * 1000f:0} ms (gc +{dg0}, full gc +{dg2}, focused={Application.isFocused}, scene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name})");
            }

            if (_summaryAt < 0f) _summaryAt = now + 60f;
            if (now >= _summaryAt)
            {
                Debug.Log($"{CouchCoopMod.Tag} [perf] {Now} last 60 s: {_frames / 60f:0} fps avg, {_slow} frames > 50 ms, worst {_worst * 1000f:0} ms, {_hitches} freezes, gc {_gc0} (full {_gc2}), vsync={QualitySettings.vSyncCount} cap={Application.targetFrameRate} queued={QualitySettings.maxQueuedFrames} focused={Application.isFocused}{Breakdown()}{Memory()}");
                _summaryAt = now + 60f;
                _frames = _slow = _hitches = _gc0 = _gc2 = 0;
                _worst = 0f;
            }
        }

        private static int SafeGc(int gen)
        {
            try { return GC.CollectionCount(gen); } catch { return 0; }
        }

        /// <summary>Called right after the game's own pacing (Manager.Update), every frame.</summary>
        public static void ApplyFramePacing()
        {
            if (!Duo.Active) return;
            int cap = Settings.FpsLimit;
            if (cap <= 0) return; // "game setting"
            if (QualitySettings.vSyncCount != 0) QualitySettings.vSyncCount = 0;
            if (Application.targetFrameRate != cap) Application.targetFrameRate = cap;
            if (QualitySettings.maxQueuedFrames != 1) QualitySettings.maxQueuedFrames = 1;
            if (!_loggedCap)
            {
                _loggedCap = true;
                Debug.Log($"{CouchCoopMod.Tag} [perf] pacing: {cap} fps in both windows (focused or not), V-Sync off, 1 queued frame");
            }
        }

        /// <summary>The local server gets a higher priority than the two game windows: it drives both.</summary>
        public static void BoostServer(Process server)
        {
            if (server == null) return;
            try
            {
                server.PriorityClass = ProcessPriorityClass.AboveNormal;
                Debug.Log($"{CouchCoopMod.Tag} [perf] local server priority: {server.PriorityClass}");
            }
            catch (Exception e) { Debug.LogWarning($"{CouchCoopMod.Tag} server priority: {e.Message}"); }
        }
    }

    [HarmonyPatch(typeof(Manager), "Update")]
    internal static class FramePacingPatch
    {
        private static void Postfix() => Perf.ApplyFramePacing();
    }
}
