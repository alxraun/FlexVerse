// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/RadioRow")]
    public partial class RadioRowTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "RadioRow",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(RadioRowChoiceScenario),
                        typeof(RadioRowDisabledScenario),
                    },
                },
            ];
    }
}
