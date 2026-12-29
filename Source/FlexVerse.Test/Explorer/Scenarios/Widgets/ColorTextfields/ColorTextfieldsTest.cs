// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ColorTextfields")]
    public partial class ColorTextfieldsTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ColorTextfields",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ColorTextfieldsControlledScenario),
                        typeof(ColorTextfieldsComponentsScenario),
                    },
                },
            ];
    }
}
