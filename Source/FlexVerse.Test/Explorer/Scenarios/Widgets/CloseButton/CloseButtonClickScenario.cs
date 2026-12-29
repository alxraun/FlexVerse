// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class CloseButtonClickScenario : Scenario
    {
        public static new string Description =>
            "A close button reports clicks beside a reset control.";

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        [State]
        private Behavior<string> Status { get; set; } = "Open";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Status: {Status.Value}  Requests: {Clicks.Value}" },
                new CloseButton
                {
                    Tooltip = "Click the close icon",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = Clicks.Value + 1;
                        Status.Target = "Close requested";
                    }),
                },
                new Button
                {
                    Label = "Reset",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = 0;
                        Status.Target = "Open";
                    }),
                },
            ];
    }
}
