// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class RadioRowDisabledScenario : Scenario
    {
        public static new string Description =>
            "Disabling both radio rows prevents changes while preserving the selected index.";

        [State]
        private Behavior<int> Choice { get; set; } = 0;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        private RadioRow Option(int index, string label) =>
            new RadioRow
            {
                Label = label,
                Checked = Choice.Value == index,
                Disabled = IsDisabled,
                Tooltip = "Toggle disabled below",
                OnValueChange =
                    (Action<bool>)(
                        v =>
                        {
                            if (v)
                                Choice = index;
                        }
                    ),
            };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Selected index: {Choice.Value}  Disabled: {IsDisabled.Value}",
                },
                Option(0, "Standard"),
                Option(1, "Express"),
                new Button
                {
                    Label = "Toggle disabled",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                },
            ];
    }
}
