// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/DelayedTextField")]
    public partial class DelayedTextFieldTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "DelayedTextField",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(DelayedTextFieldValueScenario),
                        typeof(DelayedTextFieldResetScenario),
                    },
                },
            ];
    }
}
