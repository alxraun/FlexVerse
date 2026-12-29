// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class HSVColorWheelValueScenario : Scenario
    {
        public static new string Description =>
            "Dragging the wheel proposes a color accepted by the owner and shown in a preview.";

        [State]
        private Behavior<Color> Selected { get; set; } = Color.white;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Color: R {Selected.Value.r:0.00}  G {Selected.Value.g:0.00}  B {Selected.Value.b:0.00}",
                },
                new HSVColorWheel
                {
                    Width = 160f.Point(),
                    Height = 160f.Point(),
                    Color = Selected,
                    Tooltip = "Drag on the color wheel",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Color>)(v => Selected = v),
                },
                new View
                {
                    Width = 160f.Point(),
                    Height = 32f.Point(),
                    BackgroundColor = Selected,
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Reset white",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Selected.Target = Color.white),
                },
            ];
    }
}
