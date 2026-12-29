// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/LabelFit")]
    public partial class LabelFitTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "LabelFit",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(LabelFitLengthScenario),
                        typeof(LabelFitWidthScenario),
                    },
                },
            ];
    }
}
