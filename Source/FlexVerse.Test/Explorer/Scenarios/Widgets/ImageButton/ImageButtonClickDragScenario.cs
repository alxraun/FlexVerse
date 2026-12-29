// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ImageButtonClickDragScenario : Scenario
    {
        public static new string Description =>
            "A real icon button reports click and drag callbacks with visible counters.";

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        [State]
        private Behavior<int> Drags { get; set; } = 0;

        [State]
        private Behavior<string> Status { get; set; } = "Ready";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Status: {Status.Value}  Clicks: {Clicks.Value}  Drags: {Drags.Value}",
                },
                new ImageButton
                {
                    Width = 48f.Point(),
                    Height = 48f.Point(),
                    Texture = TexButton.Info,
                    Mode = ImageButtonMode.Normal,
                    Tooltip = "Click or drag this icon",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = Clicks.Value + 1;
                        Status.Target = "Clicked";
                    }),
                    OnDrag = new Action(() =>
                    {
                        Drags.Target = Drags.Value + 1;
                        Status.Target = "Dragged";
                    }),
                },
                new Button
                {
                    Label = "Reset counters",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = 0;
                        Drags.Target = 0;
                        Status.Target = "Ready";
                    }),
                },
            ];
    }
}
