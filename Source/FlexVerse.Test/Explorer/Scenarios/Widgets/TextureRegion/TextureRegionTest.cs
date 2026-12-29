// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/TextureRegion")]
    public partial class TextureRegionTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "TextureRegion",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(TextureRegionUVScenario),
                        typeof(TextureRegionSwapScenario),
                    },
                },
            ];
    }
}
