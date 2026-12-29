// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DraggableButtonStyleScenario : Scenario
    {
        public static new string Description =>
            "Toggles background and disabled state while callback status remains visible.";

        [State]
        private Behavior<bool> ShowBackground { get; set; } = true;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        [State]
        private Behavior<string> Status { get; set; } = "Ready";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Status: {Status.Value}  Background: {ShowBackground.Value}  Disabled: {IsDisabled.Value}",
                },
                new DraggableButton
                {
                    Label = "Styled draggable",
                    DrawButtonBackground = ShowBackground,
                    Disabled = IsDisabled,
                    Color = Color.cyan,
                    TextAlign = TextAnchor.MiddleCenter,
                    Tooltip = "Try dragging or clicking",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Status.Target = "Clicked"),
                    OnDrag = new Action(() => Status.Target = "Dragged"),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Toggle background",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                ShowBackground.Target = !ShowBackground.Value
                            ),
                        },
                        new Button
                        {
                            Label = "Toggle disabled",
                            OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                        },
                    },
                },
            ];
    }
}
