// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class BackButtonClickScenario : Scenario
    {
        public static new string Description =>
            "A back button reports clicks and a reset button clears its counter.";

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        [State]
        private Behavior<string> Status { get; set; } = "No clicks yet";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Clicks: {Clicks.Value}  Status: {Status.Value}" },
                new BackButton
                {
                    Label = "Back",
                    Tooltip = "Click the styled back button",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = Clicks.Value + 1;
                        Status.Target = "Back clicked";
                    }),
                },
                new Button
                {
                    Label = "Reset",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = 0;
                        Status.Target = "No clicks yet";
                    }),
                },
            ];
    }
}
