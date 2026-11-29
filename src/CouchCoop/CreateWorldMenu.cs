using HarmonyLib;
using UnityEngine;

namespace CouchCoop
{
    /// <summary>
    /// "New world" for the local server uses the game's own world creation menu (name, mode, seed, generation
    /// settings, content): the hub opens it in "server" mode, and its Create button then keeps the world for the
    /// server (<see cref="ServerWorld.CreateFromMenu"/>) instead of creating a solo world and asking for a character.
    /// Leaving the menu any other way (back) ends server mode, so the solo "Play" menu always behaves as usual.
    /// </summary>
    internal static class CreateWorldMenu
    {
        /// <summary>True while the creation menu was opened from the hub, for the server.</summary>
        public static bool ForServer { get; private set; }

        public static bool AtTitle
        {
            get
            {
                try { return Manager.menu != null && Manager.main != null && Manager.main.currentSceneHandler != null && !Manager.main.currentSceneHandler.isInGame; }
                catch { return false; }
            }
        }

        /// <summary>Opens the game's creation menu for a new server world. Returns an error message, or null.</summary>
        public static string Open()
        {
            if (!ServerWorld.NoServerRunning) return L10n.T("world.stopFirst");
            if (!AtTitle) return L10n.T("world.atTitle");
            ForServer = true;
            Manager.menu.PushMenu(RadicalMenu.MenuType.CREATE_WORLD);
            Debug.Log($"{CouchCoopMod.Tag} world creation menu opened for the local server");
            return null;
        }

        internal static void End() => ForServer = false;
    }

    /// <summary>Create button of the creation menu, in server mode: the world goes to the server.</summary>
    [HarmonyPatch(typeof(WorldSettingsMenu), nameof(WorldSettingsMenu.CreateWorldFromCurrentSettings))]
    internal static class CreateMenuPatch
    {
        private static readonly AccessTools.FieldRef<WorldSettingsMenu, WorldInfo> MenuInfo =
            AccessTools.FieldRefAccess<WorldSettingsMenu, WorldInfo>("_worldInfo");

        private static bool Prefix(WorldSettingsMenu __instance)
        {
            if (!CreateWorldMenu.ForServer || !__instance.isCreateNewWorldMenu) return true;
            var info = MenuInfo(__instance);
            if (info == null) return true;
            if (info.worldGenerationType != WorldGenerationType.FullRelease) info.worldGenerationSettings.Clear(); // as the game does
            string msg = ServerWorld.CreateFromMenu(info);
            Manager.menu.PopMenu(); // back to the title screen (ends server mode, see CreateMenuClosePatch)
            UI.Hub.Notify(msg, 8f);
            return false;
        }
    }

    /// <summary>The creation menu is closed (created or cancelled): server mode ends.</summary>
    [HarmonyPatch(typeof(WorldSettingsMenu), nameof(WorldSettingsMenu.Deactivate))]
    internal static class CreateMenuClosePatch
    {
        private static void Postfix(WorldSettingsMenu __instance, bool pop)
        {
            if (pop && __instance.isCreateNewWorldMenu) CreateWorldMenu.End();
        }
    }
}
