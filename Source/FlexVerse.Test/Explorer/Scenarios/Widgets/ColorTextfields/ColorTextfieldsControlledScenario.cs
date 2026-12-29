// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorTextfieldsControlledScenario : Scenario
    {
        public static new string Description =>
            "Editing RGB or HSV component fields proposes a color accepted by the owner.";

        [State]
        private Behavior<Color> Selected { get; set; } = new Color(0.85f, 0.4f, 0.2f);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Selected: R {Selected.Value.r:0.00}  G {Selected.Value.g:0.00}  B {Selected.Value.b:0.00}",
                },
                new ColorTextfields
                {
                    Width = 240f.Point(),
                    Color = Selected,
                    Tooltip = "Edit RGB or HSV components",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Color>)(v => Selected = v),
                },
                new View
                {
                    Width = 120f.Point(),
                    Height = 36f.Point(),
                    BackgroundColor = Selected,
                    MarginTop = 8f.Point(),
                },
            ];
    }
}
