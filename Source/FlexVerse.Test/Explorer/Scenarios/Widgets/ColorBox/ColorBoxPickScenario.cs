// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorBoxPickScenario : Scenario
    {
        public static new string Description =>
            "Clicking the swatch proposes its box color; the owner adopts and previews it.";

        [State]
        private Behavior<Color> Selected { get; set; } = Color.red;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Selected: R {Selected.Value.r:0.00}  G {Selected.Value.g:0.00}  B {Selected.Value.b:0.00}",
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    AlignItems = Align.Center,
                    MarginTop = 10f.Point(),
                    Children = new WidgetList
                    {
                        new ColorBox
                        {
                            Color = Selected,
                            BoxColor = Color.cyan,
                            ColorSize = 32,
                            ColorPadding = 4,
                            Tooltip = "Click to choose cyan",
                            OnValueChange = (Action<Color>)(v => Selected = v),
                        },
                        new Label
                        {
                            Content = "  Click the swatch to adopt cyan",
                            MarginLeft = 6f.Point(),
                        },
                    },
                },
                new View
                {
                    Width = 160f.Point(),
                    Height = 40f.Point(),
                    BackgroundColor = Selected,
                    MarginTop = 10f.Point(),
                },
                new Button
                {
                    Label = "Reset to red",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Selected.Target = Color.red),
                },
            ];
    }
}
