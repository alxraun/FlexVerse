// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ThingIcon")]
    public partial class ThingIconTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ThingIcon",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ThingIconDefScenario),
                        typeof(ThingIconStuffScenario),
                    },
                },
            ];
    }
}
