// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LabelFitLengthScenario : Scenario
    {
        public static new string Description =>
            "Cycles short, medium and long text inside a fixed narrow box to show font shrinking and ellipsis.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly string[] Texts =
        {
            "Short",
            "A medium label that fits",
            "A very long label that must shrink or ellipsize to fit the narrow box",
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        "LabelFit keeps a fixed width; overflow shrinks to Tiny and then ellipsizes.",
                    Width = 560f.Point(),
                    MarginBottom = 8f.Point(),
                },
                new View
                {
                    Width = 150f.Point(),
                    Height = 28f.Point(),
                    BackgroundColor = Color.gray,
                    Children = new WidgetList
                    {
                        new LabelFit
                        {
                            Width = 140f.Point(),
                            Height = 22f.Point(),
                            Content = Texts[Index.Value],
                            Tooltip = "LabelFit inside a fixed width",
                        },
                    },
                },
                new Button
                {
                    Label = "Next text",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Texts.Length),
                },
            ];
    }
}
