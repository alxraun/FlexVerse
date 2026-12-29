// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class FrequencySliderValueScenario : Scenario
    {
        public static new string Description =>
            "A vertical frequency slider reports proposed values into owner state.";

        [State]
        private Behavior<float> Frequency { get; set; } = 5f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Frequency: {Frequency.Value:0.0}" },
                new FrequencySlider
                {
                    Width = 340f.Point(),
                    Value = Frequency,
                    MinValue = 1f,
                    MaxValue = 25f,
                    Tooltip = "Drag the frequency slider",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Frequency = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Lower",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                Frequency.Target = Mathf.Max(1f, Frequency.Value - 1f)
                            ),
                        },
                        new Button
                        {
                            Label = "Raise",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                Frequency.Target = Mathf.Min(25f, Frequency.Value + 1f)
                            ),
                        },
                        new Button
                        {
                            Label = "Reset",
                            OnClick = new Action(() => Frequency.Target = 5f),
                        },
                    },
                },
            ];
    }
}
