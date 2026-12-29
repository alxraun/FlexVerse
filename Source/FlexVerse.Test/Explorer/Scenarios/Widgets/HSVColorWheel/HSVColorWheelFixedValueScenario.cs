// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class HSVColorWheelFixedValueScenario : Scenario
    {
        public static new string Description =>
            "Uses a fixed brightness override and a disabled toggle on the controlled wheel.";

        [State]
        private Behavior<Color> Selected { get; set; } = new Color(0.2f, 0.5f, 1f);

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Fixed brightness 0.75  Disabled: {IsDisabled.Value}" },
                new HSVColorWheel
                {
                    Width = 160f.Point(),
                    Height = 160f.Point(),
                    Color = Selected,
                    ColorValueOverride = (float?)0.75f,
                    Disabled = IsDisabled,
                    Tooltip = "Wheel with brightness override",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Color>)(v => Selected = v),
                },
                new View
                {
                    Width = 160f.Point(),
                    Height = 30f.Point(),
                    BackgroundColor = Selected,
                    MarginTop = 8f.Point(),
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
