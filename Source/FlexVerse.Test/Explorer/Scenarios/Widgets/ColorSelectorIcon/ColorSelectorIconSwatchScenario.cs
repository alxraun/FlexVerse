// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorSelectorIconSwatchScenario : Scenario
    {
        public static new string Description =>
            "Toggles between a tinted icon and the DrawColor block fallback with cycled colors.";

        [State]
        private Behavior<Color> Tint { get; set; } = Color.red;

        [State]
        private Behavior<bool> UseIcon { get; set; } = false;

        private Texture CurrentIcon => UseIcon.Value ? (Texture)TexButton.Info : null;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"UseIcon: {UseIcon.Value}  DrawColor fallback: {!UseIcon.Value}",
                },
                new ColorSelectorIcon
                {
                    Width = 64f.Point(),
                    Height = 64f.Point(),
                    Icon = CurrentIcon,
                    Color = Tint,
                    DrawColor = true,
                    Tooltip = "Icon tint or solid color block",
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
                            Label = "Toggle icon / color block",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => UseIcon.Target = !UseIcon.Value),
                        },
                        new Button
                        {
                            Label = "Cycle color",
                            OnClick = new Action(() =>
                                Tint.Target =
                                    Tint.Value == Color.red ? Color.green
                                    : Tint.Value == Color.green ? Color.blue
                                    : Color.red
                            ),
                        },
                    },
                },
            ];
    }
}
