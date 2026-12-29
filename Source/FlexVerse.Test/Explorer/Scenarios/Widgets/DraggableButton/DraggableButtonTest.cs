// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/DraggableButton")]
    public partial class DraggableButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "DraggableButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(DraggableButtonClickDragScenario),
                        typeof(DraggableButtonStyleScenario),
                    },
                },
            ];
    }
}
