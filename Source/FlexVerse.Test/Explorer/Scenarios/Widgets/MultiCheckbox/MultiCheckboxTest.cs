// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/MultiCheckbox")]
    public partial class MultiCheckboxTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "MultiCheckbox",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(MultiCheckboxStatesScenario),
                        typeof(MultiCheckboxDisabledScenario),
                    },
                },
            ];
    }
}
