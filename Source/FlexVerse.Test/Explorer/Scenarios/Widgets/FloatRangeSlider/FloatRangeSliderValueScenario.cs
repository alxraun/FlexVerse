// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class FloatRangeSliderValueScenario : Scenario
    {
        public static new string Description =>
            "Dragging either bound proposes a FloatRange that the owner accepts.";

        [State]
        private Behavior<FloatRange> Range { get; set; } = new FloatRange(0.2f, 0.8f);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Range: {Range.Value.min:0.00} to {Range.Value.max:0.00}" },
                new FloatRangeSlider
                {
                    Width = 340f.Point(),
                    Value = Range,
                    MinValue = 0f,
                    MaxValue = 1f,
                    Tooltip = "Drag both range handles",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<FloatRange>)(v => Range = v),
                },
            ];
    }
}
