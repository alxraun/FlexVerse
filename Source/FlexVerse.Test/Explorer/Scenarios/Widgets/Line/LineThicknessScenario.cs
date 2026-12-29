// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LineThicknessScenario : Scenario
    {
        public static new string Description =>
            "Buttons change line thickness on a cyan horizontal line over a dark panel.";

        [State]
        private Behavior<float> Thickness { get; set; } = 2f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Thickness: {Thickness.Value:0.0}" },
                new View
                {
                    Width = 320f.Point(),
                    Height = 70f.Point(),
                    BackgroundColor = new Color(0.08f, 0.1f, 0.12f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Line
                        {
                            Width = 300f.Point(),
                            Height = 50f.Point(),
                            MarginAll = 10f.Point(),
                            Start = new Vector2(0f, 0.5f),
                            End = new Vector2(1f, 0.5f),
                            Thickness = Thickness,
                            Color = Color.cyan,
                        },
                    },
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Thin 1",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Thickness.Target = 1f),
                        },
                        new Button
                        {
                            Label = "Medium 4",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Thickness.Target = 4f),
                        },
                        new Button
                        {
                            Label = "Thick 8",
                            OnClick = new Action(() => Thickness.Target = 8f),
                        },
                    },
                },
            ];
    }
}
