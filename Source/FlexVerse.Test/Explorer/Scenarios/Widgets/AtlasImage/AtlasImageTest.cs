// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/AtlasImage")]
    public partial class AtlasImageTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "AtlasImage",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(AtlasImageDrawTopScenario),
                        typeof(AtlasImageAtlasSwapScenario),
                    },
                },
            ];
    }
}
