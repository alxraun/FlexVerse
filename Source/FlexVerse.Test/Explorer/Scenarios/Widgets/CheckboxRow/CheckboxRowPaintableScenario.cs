// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class CheckboxRowPaintableScenario : Scenario
    {
        public static new string Description =>
            "Paintable rows support dragging across them; a disabled row stays fixed.";

        [State]
        private Behavior<bool> Messages { get; set; } = true;

        [State]
        private Behavior<bool> Alerts { get; set; } = false;

        [State]
        private Behavior<bool> Locked { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Messages: {Messages.Value}  Alerts: {Alerts.Value}  Disabled: {Locked.Value}",
                    MarginBottom = 6f.Point(),
                },
                new CheckboxRow
                {
                    Label = "Messages",
                    Checked = Messages,
                    Paintable = true,
                    Disabled = Locked,
                    OnValueChange = (Action<bool>)(v => Messages = v),
                },
                new CheckboxRow
                {
                    Label = "Alerts",
                    Checked = Alerts,
                    Paintable = true,
                    Disabled = Locked,
                    OnValueChange = (Action<bool>)(v => Alerts = v),
                },
                new CheckboxRow
                {
                    Label = "Always locked row",
                    Checked = true,
                    Disabled = true,
                },
                new Button
                {
                    Label = "Toggle row disabled",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Locked.Target = !Locked.Value),
                },
            ];
    }
}
