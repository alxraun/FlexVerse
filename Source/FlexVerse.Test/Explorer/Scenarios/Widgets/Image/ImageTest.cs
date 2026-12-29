// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/Image")]
    public partial class ImageTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "Image",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(ImageResizeModeScenario),
                        typeof(ImageTintRadiusScenario),
                    },
                },
            ];
    }
}
