// parents: @.frostline/graph/m-flexverse-root.xml

using Verse;

namespace FlexVerse
{
    /// <summary>Provides the RimWorld mod entry point and settings bootstrap.</summary>
    public class FlexVerseMod : Mod
    {
        /// <summary>Gets the shared FlexVerse settings instance.</summary>
        public static FlexVerseSettings Settings { get; private set; }

        /// <summary>Loads framework settings.</summary>
        public FlexVerseMod(ModContentPack content)
            : base(content)
        {
            Settings = GetSettings<FlexVerseSettings>();
        }
    }
}
