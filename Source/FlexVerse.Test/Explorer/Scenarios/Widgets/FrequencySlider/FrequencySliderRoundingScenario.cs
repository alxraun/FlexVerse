// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class FrequencySliderRoundingScenario : Scenario
    {
        public static new string Description =>
            "Compares rounding to integers against fractional values with a disabled toggle.";

        [State]
        private Behavior<float> Frequency { get; set; } = 2.5f;

        [State]
        private Behavior<bool> RoundToInt { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Value: {Frequency.Value:0.00}  RoundToInt: {RoundToInt.Value}",
                },
                new FrequencySlider
                {
                    Width = 340f.Point(),
                    Value = Frequency,
                    MinValue = 0.1f,
                    MaxValue = 10f,
                    RoundToInt = RoundToInt,
                    Tooltip = "Rounding slider",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Frequency = v),
                },
                new Button
                {
                    Label = "Toggle integer rounding",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => RoundToInt.Target = !RoundToInt.Value),
                },
            ];
    }
}
