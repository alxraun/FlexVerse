// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorTemperatureBarControlledScenario : Scenario
    {
        public static new string Description =>
            "Dragging proposes a temperature color accepted by the owner; presets update visibly.";

        [State]
        private Behavior<Color> Selected { get; set; } = Color.white;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Color: R {Selected.Value.r:0.00}  G {Selected.Value.g:0.00}  B {Selected.Value.b:0.00}",
                },
                new ColorTemperatureBar
                {
                    Width = 320f.Point(),
                    Height = 34f.Point(),
                    Color = Selected,
                    Tooltip = "Drag to adjust color temperature",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Color>)(v => Selected = v),
                },
                new View
                {
                    Width = 140f.Point(),
                    Height = 36f.Point(),
                    BackgroundColor = Selected,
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
                            Label = "Warm preset",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                Selected.Target = new Color(1f, 0.62f, 0.28f)
                            ),
                        },
                        new Button
                        {
                            Label = "Cool preset",
                            OnClick = new Action(() =>
                                Selected.Target = new Color(0.72f, 0.84f, 1f)
                            ),
                        },
                    },
                },
            ];
    }
}
