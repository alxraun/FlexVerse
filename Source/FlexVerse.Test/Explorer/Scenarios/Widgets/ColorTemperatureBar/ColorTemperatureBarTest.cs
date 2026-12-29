// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ColorTemperatureBar")]
    public partial class ColorTemperatureBarTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ColorTemperatureBar",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ColorTemperatureBarControlledScenario),
                        typeof(ColorTemperatureBarLockedScenario),
                    },
                },
            ];
    }
}
