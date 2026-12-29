// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/BackButton")]
    public partial class BackButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "BackButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(BackButtonClickScenario),
                        typeof(BackButtonDisabledScenario),
                    },
                },
            ];
    }
}
