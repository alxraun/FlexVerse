// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/Dropdown")]
    public partial class DropdownTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "Dropdown",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(DropdownSelectionScenario),
                        typeof(DropdownIconMenuScenario),
                    },
                },
            ];
    }
}
