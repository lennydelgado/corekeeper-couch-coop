# Changelog

## 1.3.6

### CouchCoop
- Fixed the P2 window freezing for good on "Loading data blocks..." since the game's update of 20 November 2026 (Unity 6000.0.59f2): P2 now moves to its half of the screen once loaded, not during the loading.
- A controller that drops and comes back now works again by itself. Rewired can rebuild it twice on reconnection, and the assignment went to the discarded copy until the controllers were saved again in the hub; it is now applied again once the controller has settled.
- A P2 window that freezes (seen while it loads, under Wine) is closed and started again by P1: P2 shows it is alive every 2 s, and P1 steps in after 60 s of silence (2 min while it starts).
- Long sessions: if the game's garbage collector stops finishing its cycles (seen once: 6.7 GB of memory after 3 hours), the mod forces one collection while the heap is still small, and logs it.

## 1.3.5

### CouchCoop
- The connection card can be hidden with the controller too: hub › *Options* › *Connection card*, in both windows (F7 still works).

## 1.3.4

### CouchCoop
- The local server uses 2 job threads instead of 4: it only runs 20 ticks per second, and the game windows get the cores.
- The `[perf]` minute summary also gives the main thread and render thread time per frame, and the memory in use.

## 1.3.3

### CouchCoop
- Zoomed-out split screen: no more black blocks along the screen edges. The game only loads the map and its light within about 40 x 26 tiles around the camera, so the zoom no longer goes past that (x4 on a 16:9 screen split top / bottom). The options show the zoom actually used.

## 1.3.2

### CouchCoop
- *Worlds* tab, new world: opens the game's own world creation menu (from the title screen). Name, mode, seed, generation settings and content go to the server, which generates the world at the next start.

## 1.3.1

### CouchCoop
- If the P2 window closes on its own during split screen (for example Mono's "Fatal error in GC" under Wine), P1 starts it again, at most twice in 5 minutes.
- Every controller button press is logged (`[pads]` lines, 80 per launch), to diagnose controllers whose buttons are not seen.

## 1.3.0

### CouchCoop
- *Split screen* tab: stop split screen (the server saves and closes).
- New *Worlds* tab: several worlds on the local server, pick the one to play, rename it (keyboard), create a new one (mode, random seed), add a solo world, bring a server world back to the solo worlds as `Coop: <name>` (the replaced solo world is backed up first).

## 1.2.1

### CouchCoop
- Split screen limits: Steam copy of the game required, local server capped at 2 players, P2 window only started by P1 (one-time token), P2 can only join the local server.

## 1.2.0

### CouchCoop
- *Split screen* tab: stop split screen, bring the server world back to the solo worlds, load a solo world into the server. Both copies ask for confirmation and back up the world they replace.

## 1.1.2

### CouchCoop
- The server world is backed up each time split screen starts (5 rotating copies in `CouchCoop/Backups/session`).
- If P1 crashes, P2 asks the server to save and stop, then closes. A server left running is reused next time instead of starting a second one.
- The hub also opens by holding both stick clicks (L3 + R3) for 1 s, for controllers whose Select is not seen (some Xbox controllers over Bluetooth). The first Select / Start press of each controller is logged.
- Each player is told when their controller disconnects and reconnects.

## 1.1.1

### CouchCoop
- macOS: the top half no longer overlaps the bottom one. Halves are placed in the screen's work area, below the menu bar (hide the menu bar automatically to use the whole screen).

## 1.1.0

### CouchCoop
- Fixed blurry, pixelated text at higher zooms: the game's UI now always renders at its native height, whatever the world zoom.
- Fixed the selection bar on the title menu sitting one line too high.
- P2 can open its own options (Select + Start or F8) and set its own zoom (`Display-scaleP2`).
- Fixed input lag in split screen: the game drops the window without focus to 30 fps. Both windows now run at the same cap (`Performance-fpsLimit`, 60 by default), with V-Sync off and one queued frame.
- The local server runs at a higher priority.
- The mod's menus no longer scan all sprites every 2 seconds.
- Freezes longer than 250 ms are logged with a timestamp (`[perf]` lines), with a summary every minute.
- macOS: optional `scripts/macos-boost.sh` keeps macOS from throttling the game processes (see docs/MACOS.md).

## 1.0.0 — first public release
Split into two mods: **CouchCoop**, for every platform, and **NotProtonFixes**, for macOS.

### CouchCoop
- Controller picker in the style of FIFA, inside a controller-friendly hub with three tabs: Controllers, Split screen and Options.
- Split screen from a single action:
  - starts the official dedicated server locally, with a copy of one of your worlds;
  - opens the P2 window only once the server is ready.
- Borderless half-screen windows, stacked (default) or side by side.
- Widened render with no black bars, using an exact integer scale.
- "Join With IP" pre-filled in both windows.
- P1 and P2 are automatically admins of the local server.
- P2 keeps separate saves and game settings. Its music is muted by default, sound effects stay on.
- Settings use the official `PugMod.API.Config` and can be edited in-game.
- English and French texts, following the game's language.
- UI drawn with the game's own bitmap fonts and UI frames (menu frame, tooltip box, hotbar slot, check boxes), at an integer scale.
- One "Scale" setting (Auto, x1 to x4) for the split-screen render (game UI and zoom) and the mod's menus.
- F11 writes a camera and render-size report to Player.log, for display issues.
- Migrates controller assignments and the server world from the "MacPad" development builds.

### NotProtonFixes
- Skips the Steam Cloud sync that crashes the first load under NotProton.
- Safe save writing: atomic `MoveFileEx` with no delete, and a reliable `FileExists`.
- Keeps running in the background under Wine. Also active in the dedicated server.
- Full macOS setup guide in docs/MACOS.md.
