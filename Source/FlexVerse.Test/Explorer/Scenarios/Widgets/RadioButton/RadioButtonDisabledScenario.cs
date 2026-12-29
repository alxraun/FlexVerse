// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class RadioButtonDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled radio ignores clicks; buttons let the owner drive checked and enabled state.";

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        [State]
        private Behavior<bool> CheckedValue { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Disabled: {IsDisabled.Value}  Checked: {CheckedValue.Value}",
                },
                new RadioButton
                {
                    Checked = CheckedValue,
                    Disabled = IsDisabled,
                    Tooltip = "Disabled radio ignores clicks",
                    MarginTop = 8f.Point(),
                    OnValueChange =
                        (Action<bool>)(
                            v =>
                            {
                                if (v)
                                    CheckedValue = v;
                            }
                        ),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Owner toggle checked",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => CheckedValue.Target = !CheckedValue.Value),
                        },
                        new Button
                        {
                            Label = "Toggle disabled",
                            OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                        },
                    },
                },
            ];
    }
}
