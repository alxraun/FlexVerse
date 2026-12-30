// parents: @.frostline/graph/s-explorer.xml

using System.Collections.Generic;

namespace FlexVerse.Test.Explorer.Showcases
{
    public partial class RimRewindSettingsPage : View
    {
        [InheritedContext]
        public Behavior<RimRewind> Session { get; set; }

        public RimRewindSettingsPage()
        {
            FlexGrow = 1f;
            FlexBasis = 0f.Point();
            MinWidth = 0f.Point();
            MinHeight = 0f.Point();
            FlexShrink = 1f;
        }

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new RimRewindSearchBar { MarginBottom = 12f.Point() },
                new RimRewindDocumentScrollView(),
            ];
    }
}
