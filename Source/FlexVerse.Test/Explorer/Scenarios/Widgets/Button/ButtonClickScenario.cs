// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ButtonClickScenario : Scenario
    {
        public static new string Description =>
            "A button counts accepted clicks and updates a visible status line.";

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        [State]
        private Behavior<string> Status { get; set; } = "Ready";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Status: {Status.Value}" },
                new Button
                {
                    Label = $"Click me ({Clicks.Value})",
                    Tooltip = "Increments the owner click counter",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = Clicks.Value + 1;
                        Status.Target = "Button clicked";
                    }),
                },
                new Button
                {
                    Label = "Reset",
                    MarginTop = 6f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = 0;
                        Status.Target = "Ready";
                    }),
                },
            ];
    }
}
