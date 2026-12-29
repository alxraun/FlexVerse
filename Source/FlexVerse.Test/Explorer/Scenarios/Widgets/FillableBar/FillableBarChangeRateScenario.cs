// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class FillableBarChangeRateScenario : Scenario
    {
        public static new string Description =>
            "Compares negative, zero and positive change-rate arrows with a left label.";

        [State]
        private Behavior<int> Rate { get; set; } = 1;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"ChangeRate: {Rate.Value}" },
                new FillableBar
                {
                    Width = 340f.Point(),
                    Value = 0.6f,
                    Label = "Fuel",
                    LabelWidth = 60,
                    ChangeRate = Rate,
                    Tooltip = "Arrow direction follows ChangeRate",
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
                            Label = "Down (-1)",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Rate.Target = -1),
                        },
                        new Button
                        {
                            Label = "None (0)",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Rate.Target = 0),
                        },
                        new Button
                        {
                            Label = "Up (+2)",
                            OnClick = new Action(() => Rate.Target = 2),
                        },
                    },
                },
            ];
    }
}
