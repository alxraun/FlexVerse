// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/ImageButton")]
    public partial class ImageButtonTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "ImageButton",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ImageButtonClickDragScenario),
                        typeof(ImageButtonModesScenario),
                    },
                },
            ];
    }
}
