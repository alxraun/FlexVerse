// parents: @.frostline/graph/m-explorer.xml

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class HorizontalSliderRangeScenario : Scenario
    {
        public static new string Description =>
            "A custom -5..5 range reports proposed values; Reset and Disabled stay visible.";

        [State]
        private Behavior<float> SliderValue { get; set; } = -2f;

        [State]
        private Behavior<bool> Locked { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Value: {SliderValue.Value:0.00}  Disabled: {Locked.Value}",
                    MarginBottom = 10f.Point(),
                },
                new HorizontalSlider
                {
                    Width = 320.Point(),
                    Height = 24.Point(),
                    Value = SliderValue,
                    MinValue = -5f,
                    MaxValue = 5f,
                    Disabled = Locked,
                    Tooltip = "Drag between -5 and 5",
                    OnValueChange = (Action<float>)(v => SliderValue = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Reset",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => SliderValue.Target = 0f),
                        },
                        new Button
                        {
                            Label = "Toggle disabled",
                            OnClick = new Action(() => Locked.Target = !Locked.Value),
                        },
                    },
                },
            ];
    }
}
