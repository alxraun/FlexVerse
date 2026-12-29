// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class MapLabelContentScenario : Scenario
    {
        public static new string Description =>
            "Cycles map-style strings over a dark backdrop using real native drawing.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly string[] Labels = { "Colony", "Raid", "Trade" };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        "MapLabel draws a centered map-style caption on its native gray backing.",
                },
                new View
                {
                    Width = 200f.Point(),
                    Height = 50f.Point(),
                    BackgroundColor = new Color(0.08f, 0.1f, 0.12f),
                    AlignItems = Align.Center,
                    JustifyContent = Justify.Center,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new MapLabel
                        {
                            Width = 180f.Point(),
                            Height = 30f.Point(),
                            Content = Labels[Index.Value],
                            Color = Color.white,
                        },
                    },
                },
                new Button
                {
                    Label = "Next label",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Labels.Length),
                },
            ];
    }
}
