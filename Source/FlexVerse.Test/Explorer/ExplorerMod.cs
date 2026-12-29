// parents: @.frostline/graph/s-explorer.xml

using HarmonyLib;
using Verse;

namespace FlexVerse.Test.Explorer
{
    public partial class ExplorerMod : Mod
    {
        public static ExplorerSettings Settings { get; private set; }

        public ExplorerMod(ModContentPack content)
            : base(content)
        {
            Settings = GetSettings<ExplorerSettings>();
            // Interactive-only mod: opt out of FlexVerse markers and apply the
            // ergonomics patches (ExplorerPatches) in every session.
            FlexVerse.Log.Enabled = false;
            new Harmony("flexverse.test.explorer").PatchAll(typeof(ExplorerMod).Assembly);
        }
    }
}
