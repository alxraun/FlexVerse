// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/InfoCardButton")]
    public partial class InfoCardButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "InfoCardButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(InfoCardButtonClickScenario),
                        typeof(InfoCardButtonSwitchScenario),
                    },
                },
            ];
    }
}
