// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ScrollableLabelContentScenario : Scenario
    {
        public static new string Description =>
            "Cycles short and long content blocks inside a fixed scrollable label.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly string[] Texts =
        {
            "Short content fits without scrolling.",
            "Paragraph one explains the widget.\n\nParagraph two adds enough lines to scroll.\n\n"
                + "Paragraph three keeps going so the content area overflows.\n\n"
                + "Paragraph four reaches the bottom of the viewport.\n\n"
                + "Paragraph five provides a final scrolling target.",
            "A different block of scrollable text.\n\n"
                + "It shows that Content replacement resets the visible text.\n\n"
                + "The final line completes the replacement.",
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Content variant: {Index.Value}" },
                new ScrollableLabel
                {
                    Width = 380f.Point(),
                    Height = 140f.Point(),
                    Content = Texts[Index.Value],
                    LongText = false,
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Next content",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Texts.Length),
                },
            ];
    }
}
