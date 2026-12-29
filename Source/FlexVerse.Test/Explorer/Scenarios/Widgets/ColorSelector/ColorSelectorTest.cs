// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ColorSelector")]
    public partial class ColorSelectorTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ColorSelector",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ColorSelectorPaletteScenario),
                        typeof(ColorSelectorDisabledScenario),
                    },
                },
            ];
    }
}
