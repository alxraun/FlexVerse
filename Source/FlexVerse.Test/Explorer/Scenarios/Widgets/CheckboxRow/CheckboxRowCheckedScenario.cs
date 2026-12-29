// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class CheckboxRowCheckedScenario : Scenario
    {
        public static new string Description =>
            "Clicking the labeled row proposes a checked value the owner accepts.";

        [State]
        private Behavior<bool> Enabled { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new CheckboxRow
                {
                    Label = "Enable notifications",
                    Checked = Enabled,
                    Tooltip = "Clicking the row toggles the value",
                    OnValueChange = (Action<bool>)(v => Enabled = v),
                },
                new Label { Content = $"Notifications: {Enabled.Value}", MarginTop = 8f.Point() },
            ];
    }
}
