// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/SubtleButton")]
    public partial class SubtleButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "SubtleButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(SubtleButtonClickScenario),
                        typeof(SubtleButtonProgressScenario),
                    },
                },
            ];
    }
}
