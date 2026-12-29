// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/IntEntry")]
    public partial class IntEntryTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "IntEntry",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(IntEntryValueScenario),
                        typeof(IntEntryMultiplierScenario),
                    },
                },
            ];
    }
}
