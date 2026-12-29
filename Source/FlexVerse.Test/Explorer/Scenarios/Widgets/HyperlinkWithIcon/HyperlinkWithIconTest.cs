// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/HyperlinkWithIcon")]
    public partial class HyperlinkWithIconTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "HyperlinkWithIcon",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(HyperlinkWithIconDefScenario),
                        typeof(HyperlinkWithIconDisabledScenario),
                    },
                },
            ];
    }
}
