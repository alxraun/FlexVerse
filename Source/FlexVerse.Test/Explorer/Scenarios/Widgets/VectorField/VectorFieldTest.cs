// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/VectorField")]
    public partial class VectorFieldTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "VectorField",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(VectorFieldValueScenario),
                        typeof(VectorFieldRangeScenario),
                    },
                },
            ];
    }
}
