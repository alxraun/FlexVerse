// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/LabelWithIcon")]
    public partial class LabelWithIconTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "LabelWithIcon",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(LabelWithIconScaleScenario),
                        typeof(LabelWithIconToggleScenario),
                    },
                },
            ];
    }
}
