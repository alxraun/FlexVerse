// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/InvisibleButton")]
    public partial class InvisibleButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "InvisibleButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(InvisibleButtonClickScenario),
                        typeof(InvisibleButtonDisabledScenario),
                    },
                },
            ];
    }
}
