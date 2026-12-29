// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LabelWithIconToggleScenario : Scenario
    {
        public static new string Description =>
            "Toggles between an icon and text-only fallback and changes the label color.";

        [State]
        private Behavior<bool> ShowIcon { get; set; } = true;

        [State]
        private Behavior<bool> Accent { get; set; } = false;

        private Texture2D CurrentIcon => ShowIcon.Value ? TexButton.Plus : null;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Icon: {ShowIcon.Value}  Accent: {Accent.Value}" },
                new LabelWithIcon
                {
                    Content = "Adjustable icon label",
                    Icon = CurrentIcon,
                    Color = Accent.Value ? Color.cyan : Color.white,
                    Tooltip = "Toggle icon or color below",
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
                            Label = "Toggle icon",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => ShowIcon.Target = !ShowIcon.Value),
                        },
                        new Button
                        {
                            Label = "Toggle color",
                            OnClick = new Action(() => Accent.Target = !Accent.Value),
                        },
                    },
                },
            ];
    }
}
