// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ColorBox")]
    public partial class ColorBoxTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ColorBox",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ColorBoxPickScenario),
                        typeof(ColorBoxPaletteScenario),
                    },
                },
            ];
    }
}
