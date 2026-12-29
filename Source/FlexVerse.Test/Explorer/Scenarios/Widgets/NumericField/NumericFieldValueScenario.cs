// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class NumericFieldValueScenario : Scenario
    {
        public static new string Description =>
            "A labeled numeric field reports proposed floats accepted by the owner.";

        [State]
        private Behavior<float> Amount { get; set; } = 2.5f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Amount: {Amount.Value:0.00}" },
                new NumericField
                {
                    Width = 300f.Point(),
                    Label = "Radius",
                    Value = Amount,
                    MinValue = 0f,
                    MaxValue = 10f,
                    Tooltip = "Type a value between 0 and 10",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Amount = v),
                },
                new Button
                {
                    Label = "Set 7.5",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Amount.Target = 7.5f),
                },
            ];
    }
}
