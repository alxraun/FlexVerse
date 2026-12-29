// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorSelectorDisabledScenario : Scenario
    {
        public static new string Description =>
            "Disabling the palette absorbs clicks and keeps the owner color unchanged.";

        [State]
        private Behavior<Color> Selected { get; set; } = new Color(0.2f, 0.6f, 0.9f);

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        private static readonly Color[] Palette =
        {
            Color.red,
            Color.green,
            Color.blue,
            Color.yellow,
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Disabled: {IsDisabled.Value}  Selected: R {Selected.Value.r:0.00} G {Selected.Value.g:0.00} B {Selected.Value.b:0.00}",
                },
                new ColorSelector
                {
                    Width = 300f.Point(),
                    Color = Selected,
                    Colors = Palette,
                    Icon = (Texture)TexButton.Plus,
                    ColorSize = 24,
                    ColorPadding = 3,
                    Disabled = IsDisabled,
                    Tooltip = "Disabled palette ignores clicks",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Color>)(v => Selected = v),
                },
                new Button
                {
                    Label = "Toggle disabled",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                },
            ];
    }
}
