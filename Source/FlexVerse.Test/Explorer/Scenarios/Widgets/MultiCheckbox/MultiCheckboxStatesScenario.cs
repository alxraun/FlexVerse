// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class MultiCheckboxStatesScenario : Scenario
    {
        public static new string Description =>
            "Buttons select Off, Partial and On states and clicking the box cycles On and Off.";

        [State]
        private Behavior<MultiCheckboxState> StateValue { get; set; } = MultiCheckboxState.Off;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"State: {StateValue.Value}" },
                new MultiCheckbox
                {
                    State = StateValue,
                    Paintable = true,
                    Tooltip = "Click to toggle On and Off",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<MultiCheckboxState>)(v => StateValue = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Off",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => StateValue.Target = MultiCheckboxState.Off),
                        },
                        new Button
                        {
                            Label = "Partial",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() =>
                                StateValue.Target = MultiCheckboxState.Partial
                            ),
                        },
                        new Button
                        {
                            Label = "On",
                            OnClick = new Action(() => StateValue.Target = MultiCheckboxState.On),
                        },
                    },
                },
            ];
    }
}
