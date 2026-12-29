// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class MultiCheckboxDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled multi checkbox absorbs clicks while the owner state and label stay visible.";

        [State]
        private Behavior<MultiCheckboxState> StateValue { get; set; } = MultiCheckboxState.Partial;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"State: {StateValue.Value}  Disabled: {IsDisabled.Value}" },
                new MultiCheckbox
                {
                    State = StateValue,
                    Disabled = IsDisabled,
                    Paintable = true,
                    Tooltip = "Disabled state absorbs clicks",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<MultiCheckboxState>)(v => StateValue = v),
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
