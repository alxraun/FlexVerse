// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class SelectableCheckboxRowSelectionScenario : Scenario
    {
        public static new string Description =>
            "Clicking the label selects the row and clicking the box checks it, both controlled.";

        [State]
        private Behavior<bool> Selected { get; set; } = false;

        [State]
        private Behavior<bool> Checked { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Selected: {Selected.Value}  Checked: {Checked.Value}" },
                new SelectableCheckboxRow
                {
                    Label = "Click label to select, box to check",
                    Selected = Selected,
                    Checked = Checked,
                    Tooltip = "Two independent controlled booleans",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<bool>)(v => Checked = v),
                    OnSelectedChange = (Action<bool>)(v => Selected = v),
                },
                new Button
                {
                    Label = "Clear both",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Selected.Target = false;
                        Checked.Target = false;
                    }),
                },
            ];
    }
}
