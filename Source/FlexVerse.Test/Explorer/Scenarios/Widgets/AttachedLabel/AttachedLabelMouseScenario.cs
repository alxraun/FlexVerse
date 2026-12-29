// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class AttachedLabelMouseScenario : Scenario
    {
        public static new string Description =>
            "Mouse-attached text follows the cursor; buttons change its text and offset.";

        [State]
        private Behavior<string> Content { get; set; } = "Hover anywhere: mouse-attached label";

        [State]
        private Behavior<Vector2> Offset { get; set; } = new Vector2(8f, 8f);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        "Move the cursor anywhere in the window to see the attached label change below.",
                    Width = 560f.Point(),
                    MarginBottom = 10f.Point(),
                },
                new AttachedLabel
                {
                    Width = 300f.Point(),
                    Height = 40f.Point(),
                    Content = Content,
                    Offset = Offset,
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Change text",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                Content.Target = Content.Value.StartsWith("Hover")
                                    ? "Second attached message"
                                    : "Hover anywhere: mouse-attached label"
                            ),
                        },
                        new Button
                        {
                            Label = "Shift offset",
                            OnClick = new Action(() =>
                                Offset.Target =
                                    Offset.Value.x == 8f
                                        ? new Vector2(120f, -80f)
                                        : new Vector2(8f, 8f)
                            ),
                        },
                    },
                },
                new Label { Content = $"Offset: ({Offset.Value.x:0}, {Offset.Value.y:0})" },
            ];
    }
}
