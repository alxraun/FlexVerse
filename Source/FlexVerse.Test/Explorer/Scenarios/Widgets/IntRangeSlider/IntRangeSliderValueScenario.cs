// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class IntRangeSliderValueScenario : Scenario
    {
        public static new string Description =>
            "Dragging bounds proposes an IntRange accepted by the owner; presets set known spans.";

        [State]
        private Behavior<IntRange> Range { get; set; } = new IntRange(20, 60);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Range: {Range.Value.min} to {Range.Value.max}" },
                new IntRangeSlider
                {
                    Width = 340f.Point(),
                    Value = Range,
                    MinValue = 0,
                    MaxValue = 100,
                    Tooltip = "Drag the integer range handles",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<IntRange>)(v => Range = v),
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
                            OnClick = new Action(() => Range.Target = new IntRange(40, 60)),
                        },
                        new Button
                        {
                            Label = "All",
                            OnClick = new Action(() => Range.Target = new IntRange(0, 100)),
                        },
                    },
                },
            ];
    }
}
