// parents: @.frostline/graph/s-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class TextFieldValueScenario : Scenario
    {
        public static new string Description => "Enter adds a line. The second field is read-only.";

        [State]
        private Behavior<string> TextValue { get; set; } = "";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new TextField
                {
                    Width = 300.Point(),
                    Height = 100.Point(),
                    Multiline = true,
                    TextAlign = TextAnchor.UpperLeft,
                    Value = TextValue,
                    OnValueChange = (Action<string>)(v => TextValue.Target = v),
                },
                new TextField
                {
                    Width = 300.Point(),
                    Height = 100.Point(),
                    Multiline = true,
                    ReadOnly = true,
                    TextAlign = TextAnchor.UpperLeft,
                    Value = TextValue,
                },
            ];
    }
}
