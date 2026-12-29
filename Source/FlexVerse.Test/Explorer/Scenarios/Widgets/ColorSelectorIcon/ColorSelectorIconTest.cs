// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ColorSelectorIcon")]
    public partial class ColorSelectorIconTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ColorSelectorIcon",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ColorSelectorIconTintScenario),
                        typeof(ColorSelectorIconSwatchScenario),
                    },
                },
            ];
    }
}
