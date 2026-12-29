// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/Highlight")]
    public partial class HighlightTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "Highlight",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(HighlightKindsScenario),
                        typeof(HighlightHoverScenario),
                    },
                },
            ];
    }
}
