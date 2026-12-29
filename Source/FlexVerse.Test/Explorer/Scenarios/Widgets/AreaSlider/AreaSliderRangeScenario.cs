// parents: @.frostline/graph/m-explorer.xml

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class AreaSliderRangeScenario : Scenario
    {
        public static new string Description =>
            "Custom X and Y ranges pass proposed points to the owner; Center and Disabled stay visible.";

        [State]
        private Behavior<Vector2> Point { get; set; } = new Vector2(0f, 5f);

        [State]
        private Behavior<bool> Locked { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Point: ({Point.Value.x:0.0}, {Point.Value.y:0.0})  Disabled: {Locked.Value}",
                    MarginBottom = 10f.Point(),
                },
                new AreaSlider
                {
                    Width = 180.Point(),
                    Height = 180.Point(),
                    Value = Point,
                    XRange = new FloatRange(-1f, 1f),
                    YRange = new FloatRange(0f, 10f),
                    Label = "Drag",
                    LabelColor = Color.cyan,
                    Disabled = Locked,
                    Tooltip = "Drag inside the square",
                    OnValueChange = (Action<Vector2>)(v => Point = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Center",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Point.Target = new Vector2(0f, 5f)),
                        },
                        new Button
                        {
                            Label = "Toggle disabled",
                            OnClick = new Action(() => Locked.Target = !Locked.Value),
                        },
                    },
                },
            ];
    }
}
