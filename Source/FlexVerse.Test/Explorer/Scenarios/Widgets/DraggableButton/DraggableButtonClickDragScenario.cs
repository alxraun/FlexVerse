// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DraggableButtonClickDragScenario : Scenario
    {
        public static new string Description =>
            "Distinguishes click and drag callbacks and displays both counters.";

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
                new DraggableButton
                {
                    Label = "Drag or click me",
                    Tooltip = "Click for OnClick, drag for OnDrag",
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
