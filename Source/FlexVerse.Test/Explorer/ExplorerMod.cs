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
            new Harmony("flexverse.test.explorer").PatchAll(typeof(ExplorerMod).Assembly);
        }
    }
}
