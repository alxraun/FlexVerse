// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class SubtleButtonClickScenario : Scenario
    {
        public static new string Description =>
            "A highlighted subtle button counts clicks and updates its progress bar and status.";

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        [State]
        private Behavior<string> Status { get; set; } = "Ready";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Status: {Status.Value}  Clicks: {Clicks.Value}" },
                new SubtleButton
                {
                    Label = "Apply",
                    Tooltip = "Click to apply and grow the bar",
                    Highlight = true,
                    BarPercent = Mathf.Min(1f, Clicks.Value * 0.25f),
                    Color = Color.white,
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = Clicks.Value + 1;
                        Status.Target = "Applied";
                    }),
                },
                new Button
                {
                    Label = "Reset",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = 0;
                        Status.Target = "Ready";
                    }),
                },
            ];
    }
}
