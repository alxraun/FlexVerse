// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class FloatRangeSliderTypingScenario : Scenario
    {
        public static new string Description =>
            "Enables typed bounds, preset buttons and a disabled toggle on the controlled range.";

        [State]
        private Behavior<FloatRange> Range { get; set; } = new FloatRange(0.25f, 0.75f);

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Range: {Range.Value.min:0.00} ~ {Range.Value.max:0.00}  Disabled: {IsDisabled.Value}",
                },
                new FloatRangeSlider
                {
                    Width = 340f.Point(),
                    Value = Range,
                    MinValue = 0f,
                    MaxValue = 1f,
                    AllowTyping = true,
                    Disabled = IsDisabled,
                    Tooltip = "Drag handles or type bounds",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<FloatRange>)(v => Range = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Narrow",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Range.Target = new FloatRange(0.4f, 0.6f)),
                        },
                        new Button
                        {
                            Label = "Toggle disabled",
                            OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                        },
                    },
                },
            ];
    }
}
