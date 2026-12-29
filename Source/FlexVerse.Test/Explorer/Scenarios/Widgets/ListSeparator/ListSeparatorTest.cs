// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ListSeparator")]
    public partial class ListSeparatorTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ListSeparator",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ListSeparatorHeadingScenario),
                        typeof(ListSeparatorListScenario),
                    },
                },
            ];
    }
}
