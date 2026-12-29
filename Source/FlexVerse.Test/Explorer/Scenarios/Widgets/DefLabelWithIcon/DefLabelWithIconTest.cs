// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/DefLabelWithIcon")]
    public partial class DefLabelWithIconTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "DefLabelWithIcon",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(DefLabelWithIconCycleScenario),
                        typeof(DefLabelWithIconChoicesScenario),
                    },
                },
            ];
    }
}
