// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/HSVColorWheel")]
    public partial class HSVColorWheelTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "HSVColorWheel",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(HSVColorWheelValueScenario),
                        typeof(HSVColorWheelFixedValueScenario),
                    },
                },
            ];
    }
}
