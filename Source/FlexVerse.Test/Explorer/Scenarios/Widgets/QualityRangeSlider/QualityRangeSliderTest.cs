// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/QualityRangeSlider")]
    public partial class QualityRangeSliderTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "QualityRangeSlider",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(QualityRangeSliderValueScenario),
                        typeof(QualityRangeSliderDisabledScenario),
                    },
                },
            ];
    }
}
