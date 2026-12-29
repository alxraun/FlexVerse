// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LongLabelTextScenario : Scenario
    {
        public static new string Description =>
            "Toggles between short and multi-paragraph content while the owner reports character count.";

        [State]
        private Behavior<bool> LongForm { get; set; } = true;

        private const string ShortText = "Short note.";

        private const string LongText =
            "LongLabel wraps its content inside the available width and measures height for the layout.\n\n"
            + "A second paragraph makes the scrolling-free paragraph block visibly taller while preserving the same component.";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Characters: {(LongForm.Value ? LongText.Length : ShortText.Length)}",
                },
                new View
                {
                    Width = 440f.Point(),
                    PaddingAll = 10f.Point(),
                    BackgroundColor = Color.gray,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new LongLabel
                        {
                            Width = 100f.Percent(),
                            Content = LongForm.Value ? LongText : ShortText,
                            Color = Color.white,
                            Tooltip = "LongLabel content changes with owner state",
                        },
                    },
                },
                new Button
                {
                    Label = "Toggle length",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => LongForm.Target = !LongForm.Value),
                },
            ];
    }
}
