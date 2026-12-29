// parents: @.frostline/graph/m-explorer.xml

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class CheckboxDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled checkbox ignores clicks while the owner can still change its checked value.";

        [State]
        private Behavior<bool> CheckedValue { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Checkbox
                {
                    Checked = CheckedValue,
                    Disabled = true,
                    Tooltip = "Disabled checkbox ignores clicks",
                },
                new Label
                {
                    Content = $"Disabled checked value: {CheckedValue.Value}",
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Owner toggles",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => CheckedValue.Target = !CheckedValue.Value),
                },
            ];
    }
}
