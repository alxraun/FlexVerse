// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/Line")]
    public partial class LineTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "Line",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(LineThicknessScenario),
                        typeof(LineEndpointsScenario),
                    },
                },
            ];
    }
}
