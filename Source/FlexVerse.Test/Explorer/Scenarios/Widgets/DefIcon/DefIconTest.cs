// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/DefIcon")]
    public partial class DefIconTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "DefIcon",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(DefIconCycleScenario),
                        typeof(DefIconStuffScenario),
                    },
                },
            ];
    }
}
