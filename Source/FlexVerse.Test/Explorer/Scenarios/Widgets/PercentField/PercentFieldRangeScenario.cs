// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class PercentFieldRangeScenario : Scenario
    {
        public static new string Description =>
            "Custom 10-90% bounds, preset buttons and a disabled toggle on a percent field.";

        [State]
        private Behavior<float> Fraction { get; set; } = 0.5f;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Fraction: {Fraction.Value:P0}  Disabled: {IsDisabled.Value}",
                },
                new PercentField
                {
                    Width = 300f.Point(),
                    Label = "Confidence",
                    Value = Fraction,
                    MinValue = 0.1f,
                    MaxValue = 0.9f,
                    Disabled = IsDisabled,
                    Tooltip = "Clamped 10%-90%",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Fraction = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Min 10%",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Fraction.Target = 0.1f),
                        },
                        new Button
                        {
                            Label = "Mid 50%",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Fraction.Target = 0.5f),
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
