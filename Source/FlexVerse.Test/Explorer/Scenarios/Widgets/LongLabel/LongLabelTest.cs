// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/LongLabel")]
    public partial class LongLabelTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "LongLabel",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(LongLabelTextScenario),
                        typeof(LongLabelColorScenario),
                    },
                },
            ];
    }
}
