// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/IntRangeSlider")]
    public partial class IntRangeSliderTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "IntRangeSlider",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(IntRangeSliderValueScenario),
                        typeof(IntRangeSliderBoundsScenario),
                    },
                },
            ];
    }
}
