// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class VectorFieldRangeScenario : Scenario
    {
        public static new string Description =>
            "Negative bounds, preset vectors and a disabled toggle on a controlled vector field.";

        [State]
        private Behavior<Vector3> DirectionValue { get; set; } = new Vector3(1f, 0f, -1f);

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Direction: ({DirectionValue.Value.x:0.##}, {DirectionValue.Value.y:0.##}, {DirectionValue.Value.z:0.##})  Disabled: {IsDisabled.Value}",
                },
                new VectorField
                {
                    Width = 360f.Point(),
                    Label = "Direction",
                    Value = DirectionValue,
                    MinValue = -5f,
                    MaxValue = 5f,
                    Disabled = IsDisabled,
                    Tooltip = "Clamped -5..5",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Vector3>)(v => DirectionValue = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Unit X",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                DirectionValue.Target = new Vector3(1f, 0f, 0f)
                            ),
                        },
                        new Button
                        {
                            Label = "Diagonal",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                DirectionValue.Target = new Vector3(1f, 1f, 1f)
                            ),
                        },
                        new Button
                        {
                            Label = "Toggle disabled",
                            OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                        },
                    },
                },
            ];
    }
}
