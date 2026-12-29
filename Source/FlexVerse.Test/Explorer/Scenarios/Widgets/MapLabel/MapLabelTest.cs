// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/MapLabel")]
    public partial class MapLabelTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "MapLabel",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(MapLabelContentScenario),
                        typeof(MapLabelColorScenario),
                    },
                },
            ];
    }
}
