// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ButtonStyleScenario : Scenario
    {
        public static new string Description =>
            "Background, font, alignment, color and disabled state change visibly.";

        [State]
        private Behavior<bool> ShowBackground { get; set; } = true;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        [State]
        private Behavior<string> Status { get; set; } = "Ready";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Status: {Status.Value}" },
                new Button
                {
                    Label = "Styled button",
                    Tooltip = "Try toggling the options below",
                    DrawButtonBackground = ShowBackground,
                    Disabled = IsDisabled,
                    Font = GameFont.Medium,
                    TextAlign = TextAnchor.MiddleCenter,
                    Color = Color.cyan,
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Status.Target = "Accepted click"),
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
