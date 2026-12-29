// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/FillableBar")]
    public partial class FillableBarTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "FillableBar",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(FillableBarValueScenario),
                        typeof(FillableBarChangeRateScenario),
                    },
                },
            ];
    }
}
