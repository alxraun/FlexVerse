// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ScrollView")]
    public partial class ScrollViewTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ScrollView",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ScrollViewVerticalScenario),
                        typeof(ScrollViewHorizontalScenario),
                    },
                },
            ];
    }
}
