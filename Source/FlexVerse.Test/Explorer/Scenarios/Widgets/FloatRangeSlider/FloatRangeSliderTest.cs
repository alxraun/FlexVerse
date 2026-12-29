// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/FloatRangeSlider")]
    public partial class FloatRangeSliderTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "FloatRangeSlider",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(FloatRangeSliderValueScenario),
                        typeof(FloatRangeSliderTypingScenario),
                    },
                },
            ];
    }
}
