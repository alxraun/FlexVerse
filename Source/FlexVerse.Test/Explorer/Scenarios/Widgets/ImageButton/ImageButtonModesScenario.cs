// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ImageButtonModesScenario : Scenario
    {
        public static new string Description =>
            "Cycles all three ImageButton modes and toggles the disabled state.";

        [State]
        private Behavior<ImageButtonMode> Mode { get; set; } = ImageButtonMode.Fitted;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        [State]
        private Behavior<string> Status { get; set; } = "Ready";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Mode: {Mode.Value}  Disabled: {IsDisabled.Value}  {Status.Value}",
                },
                new ImageButton
                {
                    Width = 56f.Point(),
                    Height = 56f.Point(),
                    Texture = TexButton.Plus,
                    Mode = Mode,
                    Disabled = IsDisabled,
                    Color = Color.white,
                    MouseoverColor = Color.cyan,
                    Tooltip = "Image button mode preview",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Status.Target = "Clicked"),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Next mode",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                Mode.Target = (ImageButtonMode)(((int)Mode.Value + 1) % 3)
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
