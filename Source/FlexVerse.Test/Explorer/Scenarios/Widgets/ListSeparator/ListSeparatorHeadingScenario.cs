// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ListSeparatorHeadingScenario : Scenario
    {
        public static new string Description =>
            "Cycles separator headings including an empty heading above two list rows.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly string[] Headings = { "Notifications", "Advanced", "" };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Heading: '{(Index.Value == 2 ? "(empty)" : Headings[Index.Value])}'",
                },
                new ListSeparator
                {
                    Width = 320f.Point(),
                    Content = Headings[Index.Value],
                    MarginTop = 8f.Point(),
                },
                new Label
                {
                    Content = "First row under the separator",
                    Width = 320f.Point(),
                    TextAlign = TextAnchor.MiddleLeft,
                },
                new Label
                {
                    Content = "Second row under the separator",
                    Width = 320f.Point(),
                    TextAlign = TextAnchor.MiddleLeft,
                },
                new Button
                {
                    Label = "Next heading",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Headings.Length),
                },
            ];
    }
}
