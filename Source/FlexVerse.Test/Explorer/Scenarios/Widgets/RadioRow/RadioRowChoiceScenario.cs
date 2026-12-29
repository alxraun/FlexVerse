// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class RadioRowChoiceScenario : Scenario
    {
        public static new string Description =>
            "Three labeled radio rows choose a priority value held by the owner.";

        [State]
        private Behavior<int> Choice { get; set; } = 1;

        private RadioRow Option(int index, string label) =>
            new RadioRow
            {
                Label = label,
                Checked = Choice.Value == index,
                Tooltip = $"Choose {label}",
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
                new Label { Content = $"Priority index: {Choice.Value}" },
                Option(0, "Normal"),
                Option(1, "High"),
                Option(2, "Urgent"),
                new Button
                {
                    Label = "Reset to Normal",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Choice.Target = 0),
                },
            ];
    }
}
