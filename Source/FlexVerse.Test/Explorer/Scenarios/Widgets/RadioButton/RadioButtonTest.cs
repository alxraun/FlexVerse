// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/RadioButton")]
    public partial class RadioButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "RadioButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(RadioButtonChoiceScenario),
                        typeof(RadioButtonDisabledScenario),
                    },
                },
            ];
    }
}
