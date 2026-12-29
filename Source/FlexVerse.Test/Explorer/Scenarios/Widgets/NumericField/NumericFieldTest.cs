// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/NumericField")]
    public partial class NumericFieldTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "NumericField",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(NumericFieldValueScenario),
                        typeof(NumericFieldBoundsScenario),
                    },
                },
            ];
    }
}
