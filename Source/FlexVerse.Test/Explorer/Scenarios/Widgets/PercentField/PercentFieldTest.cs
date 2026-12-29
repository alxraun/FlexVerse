// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/PercentField")]
    public partial class PercentFieldTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "PercentField",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(PercentFieldValueScenario),
                        typeof(PercentFieldRangeScenario),
                    },
                },
            ];
    }
}
