// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DraggableBarTargetScenario : Scenario
    {
        public static new string Description =>
            "Dragging proposes a new target while the current value remains visible.";

        [State]
        private Behavior<float> Target { get; set; } = 0.6f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Current: 0.35  Target: {Target.Value:0.00}" },
                new DraggableBar
                {
                    Width = 320f.Point(),
                    Value = 0.35f,
                    TargetValue = Target,
                    MinValue = 0f,
                    MaxValue = 1f,
                    Increments = 20,
                    Tooltip = "Drag the target marker",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Target = v),
                },
                new Label
                {
                    Content = $"Accepted target: {Target.Value:0.00}",
                    MarginTop = 8f.Point(),
                },
            ];
    }
}
