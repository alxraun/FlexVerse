// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class TextAreaReadOnlyScenario : Scenario
    {
        public static new string Description =>
            "Toggles ReadOnly and Disabled on a multi-line field while text stays owner-controlled.";

        [State]
        private Behavior<string> Notes { get; set; } =
            "Read-only reference text.\nToggle below to edit.";

        [State]
        private Behavior<bool> ReadOnlyMode { get; set; } = true;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"ReadOnly: {ReadOnlyMode.Value}  Disabled: {IsDisabled.Value}",
                },
                new TextArea
                {
                    Width = 360f.Point(),
                    Value = Notes,
                    Label = "Notes",
                    ReadOnly = ReadOnlyMode,
                    Disabled = IsDisabled,
                    Tooltip = "Toggle editability below",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<string>)(v => Notes = v),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Toggle read-only",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => ReadOnlyMode.Target = !ReadOnlyMode.Value),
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
