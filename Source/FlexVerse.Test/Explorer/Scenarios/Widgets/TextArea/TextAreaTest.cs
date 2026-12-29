// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/TextArea")]
    public partial class TextAreaTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "TextArea",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(TextAreaValueScenario),
                        typeof(TextAreaReadOnlyScenario),
                    },
                },
            ];
    }
}
