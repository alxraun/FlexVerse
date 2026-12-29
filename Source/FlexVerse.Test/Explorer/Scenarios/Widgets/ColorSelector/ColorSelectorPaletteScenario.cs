// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorSelectorPaletteScenario : Scenario
    {
        public static new string Description =>
            "A real icon and a multi-swatch palette report the accepted color to the owner.";

        [State]
        private Behavior<Color> Selected { get; set; } = Color.white;

        private static readonly Color[] Palette =
        {
            Color.white,
            Color.gray,
            Color.red,
            Color.green,
            Color.blue,
            Color.yellow,
            Color.cyan,
            Color.magenta,
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        "Click a palette swatch; the icon and preview follow the selected color.",
                    MarginBottom = 8f.Point(),
                },
                new ColorSelector
                {
                    Width = 320f.Point(),
                    Color = Selected,
                    Colors = Palette,
                    Icon = (Texture)TexButton.Info,
                    Tooltip = "Choose a color",
                    OnValueChange = (Action<Color>)(v => Selected = v),
                },
                new View
                {
                    Width = 120f.Point(),
                    Height = 36f.Point(),
                    BackgroundColor = Selected,
                    MarginTop = 8f.Point(),
                },
                new Label
                {
                    Content =
                        $"Selected: R {Selected.Value.r:0.00}  G {Selected.Value.g:0.00}  B {Selected.Value.b:0.00}",
                    MarginTop = 4f.Point(),
                },
            ];
    }
}
