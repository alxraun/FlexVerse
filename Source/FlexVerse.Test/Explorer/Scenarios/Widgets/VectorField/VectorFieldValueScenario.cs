// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class VectorFieldValueScenario : Scenario
    {
        public static new string Description =>
            "Editing X, Y and Z component fields proposes a Vector3 accepted by the owner.";

        [State]
        private Behavior<Vector3> Offset { get; set; } = new Vector3(1f, 2f, 3f);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Offset: ({Offset.Value.x:0.##}, {Offset.Value.y:0.##}, {Offset.Value.z:0.##})",
                },
                new VectorField
                {
                    Width = 340f.Point(),
                    Label = "Offset",
                    Value = Offset,
                    MinValue = 0f,
                    MaxValue = 10f,
                    Tooltip = "Edit X, Y and Z",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Vector3>)(v => Offset = v),
                },
                new Button
                {
                    Label = "Zero",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Offset.Target = Vector3.zero),
                },
            ];
    }
}
