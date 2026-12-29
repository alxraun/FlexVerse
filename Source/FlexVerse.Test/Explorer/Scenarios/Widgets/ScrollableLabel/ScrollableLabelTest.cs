// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ScrollableLabel")]
    public partial class ScrollableLabelTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ScrollableLabel",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ScrollableLabelLongTextScenario),
                        typeof(ScrollableLabelContentScenario),
                    },
                },
            ];
    }
}
