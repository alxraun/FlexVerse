// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LineEndpointsScenario : Scenario
    {
        public static new string Description =>
            "Buttons change the fractional end point of a yellow line inside a dark box.";

        [State]
        private Behavior<Vector2> EndPoint { get; set; } = new Vector2(1f, 1f);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"End point: ({EndPoint.Value.x:0.0}, {EndPoint.Value.y:0.0})",
                },
                new View
                {
                    Width = 260f.Point(),
                    Height = 140f.Point(),
                    BackgroundColor = new Color(0.08f, 0.1f, 0.12f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Line
                        {
                            Width = 240f.Point(),
                            Height = 120f.Point(),
                            MarginAll = 10f.Point(),
                            Start = new Vector2(0f, 0f),
                            End = EndPoint,
                            Thickness = 3f,
                            Color = Color.yellow,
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
                            Label = "Diagonal",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => EndPoint.Target = new Vector2(1f, 1f)),
                        },
                        new Button
                        {
                            Label = "Horizontal",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => EndPoint.Target = new Vector2(1f, 0.5f)),
                        },
                        new Button
                        {
                            Label = "Vertical",
                            OnClick = new Action(() => EndPoint.Target = new Vector2(0f, 1f)),
                        },
                    },
                },
            ];
    }
}
