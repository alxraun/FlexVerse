// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class IntRangeSliderBoundsScenario : Scenario
    {
        public static new string Description =>
            "Uses narrower custom bounds and a disabled toggle while keeping the range visible.";

        [State]
        private Behavior<IntRange> Range { get; set; } = new IntRange(10, 40);

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Bounds 0..50  Range: {Range.Value.min}~{Range.Value.max}  Disabled: {IsDisabled.Value}",
                },
                new IntRangeSlider
                {
                    Width = 340f.Point(),
                    Value = Range,
                    MinValue = 0,
                    MaxValue = 50,
                    Disabled = IsDisabled,
                    Tooltip = "Bounded integer range",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<IntRange>)(v => Range = v),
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
