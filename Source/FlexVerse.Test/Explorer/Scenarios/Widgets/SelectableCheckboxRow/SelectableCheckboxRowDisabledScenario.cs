// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class SelectableCheckboxRowDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled selectable row preserves both values while the owner toggles disabled state.";

        [State]
        private Behavior<bool> Selected { get; set; } = true;

        [State]
        private Behavior<bool> Checked { get; set; } = true;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Disabled: {IsDisabled.Value}  Selected: {Selected.Value}  Checked: {Checked.Value}",
                },
                new SelectableCheckboxRow
                {
                    Label = "Disabled selectable row",
                    Selected = Selected,
                    Checked = Checked,
                    Disabled = IsDisabled,
                    Tooltip = "Toggle disabled below",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<bool>)(v => Checked = v),
                    OnSelectedChange = (Action<bool>)(v => Selected = v),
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
