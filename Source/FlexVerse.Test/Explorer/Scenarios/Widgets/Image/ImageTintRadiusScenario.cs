// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ImageTintRadiusScenario : Scenario
    {
        public static new string Description =>
            "Tints a real texture instance and toggles rounded corners against a backdrop.";

        [State]
        private Behavior<Color> Tint { get; set; } = Color.white;

        [State]
        private Behavior<float> Radius { get; set; } = 0f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Tint: R {Tint.Value.r:0.00} G {Tint.Value.g:0.00} B {Tint.Value.b:0.00}  Radius: {Radius.Value:0}",
                },
                new View
                {
                    Width = 140f.Point(),
                    Height = 140f.Point(),
                    BackgroundColor = new Color(0.12f, 0.15f, 0.18f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Image
                        {
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            TextureInstance = TexButton.Info,
                            TintColor = Tint,
                            BorderRadius = Radius,
                            ResizeMode = ImageResizeMode.ScaleToFit,
                            Tooltip = "Tinted texture instance",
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
                            Label = "White",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Tint.Target = Color.white),
                        },
                        new Button
                        {
                            Label = "Cyan",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Tint.Target = Color.cyan),
                        },
                        new Button
                        {
                            Label = "Toggle corners",
                            OnClick = new Action(() =>
                                Radius.Target = Radius.Value > 0f ? 0f : 28f
                            ),
                        },
                    },
                },
            ];
    }
}
