// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class AttachedLabelOffsetScenario : Scenario
    {
        public static new string Description =>
            "Four buttons place the mouse-attached label at different cursor offsets.";

        [State]
        private Behavior<Vector2> Offset { get; set; } = new Vector2(90f, 90f);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        "Hover inside the window and pick a placement for the attached label.",
                    Width = 560f.Point(),
                    MarginBottom = 10f.Point(),
                },
                new AttachedLabel
                {
                    Width = 300f.Point(),
                    Height = 40f.Point(),
                    Content = "Attached offset sample",
                    Offset = Offset,
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    FlexWrap = Wrap.Wrap,
                    JustifyContent = Justify.Center,
                    Width = 420f.Point(),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Top left",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Offset.Target = new Vector2(-120f, -60f)),
                        },
                        new Button
                        {
                            Label = "Top right",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Offset.Target = new Vector2(60f, -60f)),
                        },
                        new Button
                        {
                            Label = "Bottom left",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Offset.Target = new Vector2(-120f, 40f)),
                        },
                        new Button
                        {
                            Label = "Bottom right",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Offset.Target = new Vector2(60f, 40f)),
                        },
                    },
                },
                new Label { Content = $"Offset: ({Offset.Value.x:0}, {Offset.Value.y:0})" },
            ];
    }
}
