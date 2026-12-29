// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class IntEntryMultiplierScenario : Scenario
    {
        public static new string Description =>
            "A multiplier toggle changes the step size of the native arrow buttons.";

        [State]
        private Behavior<int> Count { get; set; } = 5;

        [State]
        private Behavior<int> Step { get; set; } = 10;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Count: {Count.Value}  Step: {Step.Value}" },
                new IntEntry
                {
                    Width = 300f.Point(),
                    Value = Count,
                    Label = "Count",
                    Multiplier = Step,
                    Tooltip = "Arrow buttons use the current multiplier",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<int>)(v => Count = v),
                },
                new Button
                {
                    Label = "Toggle step x1 / x10",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Step.Target = Step.Value == 10 ? 1 : 10),
                },
            ];
    }
}
