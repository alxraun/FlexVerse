// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/SelectableCheckboxRow")]
    public partial class SelectableCheckboxRowTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "SelectableCheckboxRow",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(SelectableCheckboxRowSelectionScenario),
                        typeof(SelectableCheckboxRowDisabledScenario),
                    },
                },
            ];
    }
}
