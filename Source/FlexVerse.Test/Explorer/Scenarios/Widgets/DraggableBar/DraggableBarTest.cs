// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/DraggableBar")]
    public partial class DraggableBarTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "DraggableBar",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(DraggableBarTargetScenario),
                        typeof(DraggableBarBandScenario),
                    },
                },
            ];
    }
}
