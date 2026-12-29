// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/CheckboxRow")]
    public partial class CheckboxRowTest : Test
    {
        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new ScenarioHost
                {
                    Prefix = "CheckboxRow",
                    Suffix = "Scenario",
                    Scenarios = new List<Type>
                    {
                        typeof(CheckboxRowCheckedScenario),
                        typeof(CheckboxRowPaintableScenario),
                    },
                },
            ];
    }
}
