// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/CloseButton")]
    public partial class CloseButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "CloseButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(CloseButtonClickScenario),
                        typeof(CloseButtonDisabledScenario),
                    },
                },
            ];
    }
}
