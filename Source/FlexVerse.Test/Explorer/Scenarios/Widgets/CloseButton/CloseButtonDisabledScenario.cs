// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class CloseButtonDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled close button ignores clicks while the owner toggles availability.";

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        [State]
        private Behavior<string> Status { get; set; } = "Enabled";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Disabled: {IsDisabled.Value}  Status: {Status.Value}" },
                new CloseButton
                {
                    Disabled = IsDisabled,
                    Tooltip = "Toggle disabled below",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Status.Target = "Close clicked"),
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
