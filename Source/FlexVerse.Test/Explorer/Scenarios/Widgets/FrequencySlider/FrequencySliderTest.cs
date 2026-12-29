// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/FrequencySlider")]
    public partial class FrequencySliderTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "FrequencySlider",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(FrequencySliderValueScenario),
                        typeof(FrequencySliderRoundingScenario),
                    },
                },
            ];
    }
}
