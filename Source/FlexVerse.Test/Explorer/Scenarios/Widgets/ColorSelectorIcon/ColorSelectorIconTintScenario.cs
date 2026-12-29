// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorSelectorIconTintScenario : Scenario
    {
        public static new string Description =>
            "A real icon is tinted by an owner-controlled color with three preset buttons.";

        [State]
        private Behavior<Color> Tint { get; set; } = Color.white;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Tint: R {Tint.Value.r:0.00}  G {Tint.Value.g:0.00}  B {Tint.Value.b:0.00}",
                },
                new ColorSelectorIcon
                {
                    Width = 64f.Point(),
                    Height = 64f.Point(),
                    Icon = (Texture)TexButton.Info,
                    Color = Tint,
                    Tooltip = "Tinted icon preview",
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
                            Label = "Yellow",
                            OnClick = new Action(() => Tint.Target = Color.yellow),
                        },
                    },
                },
            ];
    }
}
