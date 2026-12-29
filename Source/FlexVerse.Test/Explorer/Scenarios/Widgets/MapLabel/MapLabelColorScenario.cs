// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class MapLabelColorScenario : Scenario
    {
        public static new string Description =>
            "Cycles map caption colors through white, cyan, yellow and red.";

        [State]
        private Behavior<int> ColorIndex { get; set; } = 0;

        private static readonly Color[] Colors =
        {
            Color.white,
            Color.cyan,
            Color.yellow,
            Color.red,
        };

        private static readonly string[] Names = { "White", "Cyan", "Yellow", "Red" };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Color: {Names[ColorIndex.Value]}" },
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
                            Content = "Outpost",
                            Color = Colors[ColorIndex.Value],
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
