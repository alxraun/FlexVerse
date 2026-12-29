// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class PercentFieldValueScenario : Scenario
    {
        public static new string Description =>
            "A labeled percent field reports fractional values accepted by the owner.";

        [State]
        private Behavior<float> Fraction { get; set; } = 0.4f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Volume: {Fraction.Value:P0}" },
                new PercentField
                {
                    Width = 280f.Point(),
                    Label = "Volume",
                    Value = Fraction,
                    MinValue = 0f,
                    MaxValue = 1f,
                    Tooltip = "Enter 0-100%",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<float>)(v => Fraction = v),
                },
                new Button
                {
                    Label = "Set 75%",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Fraction.Target = 0.75f),
                },
            ];
    }
}
