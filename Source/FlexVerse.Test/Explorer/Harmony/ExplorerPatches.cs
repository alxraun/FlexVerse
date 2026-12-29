// parents: @.frostline/graph/s-explorer.xml

using HarmonyLib;
using LudeonTK;
using Verse;

namespace FlexVerse.Test.Explorer
{
    /// <summary>
    /// Interactive ergonomics patches, applied in every session that loads
    /// the Explorer mod (s-explorer.interactive-only-mod).
    /// </summary>
    [HarmonyPatch]
    internal static class ExplorerPatches
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(UIRoot), nameof(UIRoot.UIRootOnGUI))]
        internal static void UIRootOnGUI_Prefix()
        {
            Explorer.HandleFullscreenInput();
        }

        /// <summary>
        /// Auto-open the Explorer once a scene is reachable: the manual
        /// branch starts on the screen, not in the debug menu.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Messages), "Notify_LoadedLevelChanged")]
        internal static void Notify_LoadedLevelChanged_Postfix()
        {
            if (GenScene.InEntryScene || GenScene.InPlayScene)
            {
                Explorer.ToggleWindow();
            }
        }

        /// <summary>
        /// Keep the dev log window closed at startup: error-level noise that
        /// is expected outside Steam (SteamAPI init failure) and mod-metadata
        /// warnings must not steal focus from the Explorer. The messages
        /// still land in Player.log — only the auto-open is suppressed; the
        /// window stays reachable from the debug menu.
        /// </summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(EditWindow_Log), "TryAutoOpen")]
        internal static bool TryAutoOpen_Prefix()
        {
            return false;
        }
    }
}
