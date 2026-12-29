// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/NoneLabel")]
    public partial class NoneLabelTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "NoneLabel",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(NoneLabelDefaultScenario),
                        typeof(NoneLabelCycleScenario),
                    },
                },
            ];
    }
}
