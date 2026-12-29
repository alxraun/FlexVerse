// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class BackButtonDisabledScenario : Scenario
    {
        public static new string Description =>
            "Disabling the back button suppresses clicks until the owner re-enables it.";

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Disabled: {IsDisabled.Value}  Clicks: {Clicks.Value}" },
                new BackButton
                {
                    Label = "Go back",
                    Disabled = IsDisabled,
                    Tooltip = "Disabled state is owner controlled",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Clicks.Target = Clicks.Value + 1),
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
