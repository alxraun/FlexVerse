// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorTemperatureBarLockedScenario : Scenario
    {
        public static new string Description =>
            "Uses a fixed brightness override and a disabled toggle to show locked interaction.";

        [State]
        private Behavior<Color> Selected { get; set; } = new Color(1f, 0.85f, 0.6f);

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Fixed value 0.75  Disabled: {IsDisabled.Value}" },
                new ColorTemperatureBar
                {
                    Width = 320f.Point(),
                    Height = 34f.Point(),
                    Color = Selected,
                    ColorValueOverride = (float?)0.75f,
                    Disabled = IsDisabled,
                    Tooltip = "Fixed brightness override",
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
                new Button
                {
                    Label = "Toggle disabled",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                },
            ];
    }
}
