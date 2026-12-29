// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class QualityRangeSliderDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled toggle locks the quality range while the owner readout stays visible.";

        [State]
        private Behavior<QualityRange> Range { get; set; } = QualityRange.All;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Range: {Range.Value.min} ~ {Range.Value.max}  Disabled: {IsDisabled.Value}",
                },
                new QualityRangeSlider
                {
                    Width = 360f.Point(),
                    Value = Range,
                    Disabled = IsDisabled,
                    Tooltip = "Toggle disabled below",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<QualityRange>)(v => Range = v),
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
