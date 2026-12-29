// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DelayedTextFieldResetScenario : Scenario
    {
        public static new string Description =>
            "Clear and rename buttons update the owner value and label of a delayed field.";

        [State]
        private Behavior<string> TextValue { get; set; } = "Search term";

        [State]
        private Behavior<string> FieldLabel { get; set; } = "Search";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new DelayedTextField
                {
                    Width = 320f.Point(),
                    Value = TextValue,
                    Label = FieldLabel,
                    Tooltip = "Owner buttons can clear text or change the label",
                    OnValueChange = (Action<string>)(v => TextValue = v),
                },
                new Label { Content = $"Value: '{TextValue.Value}'", MarginTop = 8f.Point() },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Clear",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => TextValue.Target = ""),
                        },
                        new Button
                        {
                            Label = "Rename label",
                            OnClick = new Action(() =>
                                FieldLabel.Target =
                                    FieldLabel.Value == "Search" ? "Filter" : "Search"
                            ),
                        },
                    },
                },
            ];
    }
}
