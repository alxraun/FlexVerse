// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class FillableBarValueScenario : Scenario
    {
        public static new string Description =>
            "Owner buttons change the fill fraction while the centered label stays visible.";

        [State]
        private Behavior<float> Amount { get; set; } = 0.35f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Amount: {Amount.Value:P0}" },
                new FillableBar
                {
                    Width = 340f.Point(),
                    Value = Amount,
                    Label = "Health",
                    Tooltip = "FillableBar driven by owner state",
                    MarginTop = 8f.Point(),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Add 15%",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                Amount.Target = Mathf.Clamp01(Amount.Value + 0.15f)
                            ),
                        },
                        new Button
                        {
                            Label = "Drain 15%",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                Amount.Target = Mathf.Clamp01(Amount.Value - 0.15f)
                            ),
                        },
                        new Button
                        {
                            Label = "Reset",
                            OnClick = new Action(() => Amount.Target = 0.35f),
                        },
                    },
                },
            ];
    }
}
