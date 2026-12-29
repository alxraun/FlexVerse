// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class QualityRangeSliderValueScenario : Scenario
    {
        public static new string Description =>
            "Dragging quality bounds proposes a QualityRange accepted by the owner.";

        [State]
        private Behavior<QualityRange> Range { get; set; } =
            new QualityRange(QualityCategory.Normal, QualityCategory.Excellent);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Quality: {Range.Value.min} to {Range.Value.max}" },
                new QualityRangeSlider
                {
                    Width = 360f.Point(),
                    Value = Range,
                    Tooltip = "Drag the quality range handles",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<QualityRange>)(v => Range = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "All",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Range.Target = QualityRange.All),
                        },
                        new Button
                        {
                            Label = "Low",
                            OnClick = new Action(() =>
                                Range.Target = new QualityRange(
                                    QualityCategory.Awful,
                                    QualityCategory.Normal
                                )
                            ),
                        },
                    },
                },
            ];
    }
}
