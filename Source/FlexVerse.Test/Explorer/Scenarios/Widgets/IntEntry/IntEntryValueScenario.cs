// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class IntEntryValueScenario : Scenario
    {
        public static new string Description =>
            "Native increment and decrement buttons propose integer changes accepted by the owner.";

        [State]
        private Behavior<int> Count { get; set; } = 3;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Count: {Count.Value}" },
                new IntEntry
                {
                    Width = 280f.Point(),
                    Value = Count,
                    Label = "Count",
                    Tooltip = "Use arrows or type a number",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<int>)(v => Count = v),
                },
                new Button
                {
                    Label = "Reset to 3",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Count.Target = 3),
                },
            ];
    }
}
