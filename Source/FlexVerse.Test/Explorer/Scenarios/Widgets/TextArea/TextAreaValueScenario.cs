// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class TextAreaValueScenario : Scenario
    {
        public static new string Description =>
            "Editing multiline notes reports the proposed string to owner state and live count.";

        [State]
        private Behavior<string> Notes { get; set; } = "First line\nSecond line";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Characters: {Notes.Value?.Length ?? 0}" },
                new TextArea
                {
                    Width = 360f.Point(),
                    Value = Notes,
                    Label = "Notes",
                    Tooltip = "Edit multiline text",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<string>)(v => Notes = v),
                },
            ];
    }
}
