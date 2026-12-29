// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/AttachedLabel")]
    public partial class AttachedLabelTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "AttachedLabel",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(AttachedLabelMouseScenario),
                        typeof(AttachedLabelOffsetScenario),
                    },
                },
            ];
    }
}
