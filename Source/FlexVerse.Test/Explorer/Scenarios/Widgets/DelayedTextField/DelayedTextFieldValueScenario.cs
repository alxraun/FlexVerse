// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DelayedTextFieldValueScenario : Scenario
    {
        public static new string Description =>
            "Edits commit to the owner value when focus leaves the delayed field.";

        [State]
        private Behavior<string> TextValue { get; set; } = "Alpha";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new DelayedTextField
                {
                    Width = 320f.Point(),
                    Value = TextValue,
                    Label = "Name",
                    Tooltip = "Commit text by leaving the field",
                    OnValueChange = (Action<string>)(v => TextValue = v),
                },
                new Label
                {
                    Content = $"Accepted value: {TextValue.Value}",
                    MarginTop = 8f.Point(),
                },
            ];
    }
}
