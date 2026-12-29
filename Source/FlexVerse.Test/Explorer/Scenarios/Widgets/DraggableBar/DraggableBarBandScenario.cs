// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DraggableBarBandScenario : Scenario
    {
        public static new string Description =>
            "Shows band percentages and a disabled toggle on a controlled target bar.";

        [State]
        private Behavior<float> Target { get; set; } = 0.5f;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        private static readonly float[] Bands = new[] { 0.25f, 0.5f, 0.75f };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Target: {Target.Value:0.00}  Disabled: {IsDisabled.Value}",
                },
                new DraggableBar
                {
                    Width = 320f.Point(),
                    Value = 0.5f,
                    TargetValue = Target,
                    MinValue = 0f,
                    MaxValue = 1f,
                    Increments = 25,
                    BandPercentages = Bands,
                    Disabled = IsDisabled,
                    Tooltip = "Band markers at 25%, 50% and 75%",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Target = v),
                },
                new Button
                {
                    Label = "Toggle disabled",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                },
            ];
    }
}
