// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LongLabelColorScenario : Scenario
    {
        public static new string Description =>
            "Cycles label colors over a dark panel while the long text stays fixed.";

        [State]
        private Behavior<int> ColorIndex { get; set; } = 0;

        private static readonly Color[] Colors =
        {
            Color.white,
            Color.cyan,
            Color.yellow,
            new Color(1f, 0.6f, 0.6f),
        };

        private static readonly string[] Names = { "White", "Cyan", "Yellow", "Salmon" };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Color: {Names[ColorIndex.Value]}" },
                new View
                {
                    Width = 440f.Point(),
                    PaddingAll = 10f.Point(),
                    BackgroundColor = new Color(0.15f, 0.15f, 0.18f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new LongLabel
                        {
                            Width = 100f.Percent(),
                            Content =
                                "Color changes on the mounted LongLabel while the text stays fixed.",
                            Color = Colors[ColorIndex.Value],
                            Tooltip = "Cycle color with the button",
                        },
                    },
                },
                new Button
                {
                    Label = "Next color",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                        ColorIndex.Target = (ColorIndex.Value + 1) % Colors.Length
                    ),
                },
            ];
    }
}
