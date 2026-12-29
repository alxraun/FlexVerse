// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/Button")]
    public partial class ButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "Button",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ButtonClickScenario),
                        typeof(ButtonStyleScenario),
                    },
                },
            ];
    }
}
