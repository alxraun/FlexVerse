// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class NumericFieldBoundsScenario : Scenario
    {
        public static new string Description =>
            "Negative bounds, preset buttons and a disabled toggle on a clamped numeric field.";

        [State]
        private Behavior<float> Temperature { get; set; } = 20f;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Temperature: {Temperature.Value:0.0}  Disabled: {IsDisabled.Value}",
                },
                new NumericField
                {
                    Width = 320f.Point(),
                    Label = "Temperature",
                    Value = Temperature,
                    MinValue = -50f,
                    MaxValue = 50f,
                    Disabled = IsDisabled,
                    Tooltip = "Clamped to -50..50",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Temperature = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Min",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Temperature.Target = -50f),
                        },
                        new Button
                        {
                            Label = "Max",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Temperature.Target = 50f),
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
