// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ScrollableLabelLongTextScenario : Scenario
    {
        public static new string Description =>
            "Toggles LongText mode on a multi-paragraph scrollable content area.";

        [State]
        private Behavior<bool> LongText { get; set; } = true;

        private const string Content =
            "Line 1: ScrollableLabel draws wrapped text with its own native scrollbar.\n"
            + "Line 2: The text stays in one component while the window stays fixed.\n"
            + "Line 3: Toggle LongText to compare the long-label drawing path.\n"
            + "Line 4: The scroll position is retained by the widget instance.\n"
            + "Line 5: More content makes the scrollbar visible immediately.\n"
            + "Line 6: Another row to keep the content taller than the viewport.\n"
            + "Line 7: Nearly at the bottom of the sample text block.\n"
            + "Line 8: Final visible row for scrolling practice.";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"LongText: {LongText.Value}" },
                new ScrollableLabel
                {
                    Width = 380f.Point(),
                    Height = 140f.Point(),
                    Content = Content,
                    LongText = LongText,
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Toggle long text mode",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => LongText.Target = !LongText.Value),
                },
            ];
    }
}
