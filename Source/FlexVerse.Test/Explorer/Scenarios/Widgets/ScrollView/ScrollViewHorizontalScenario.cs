// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ScrollViewHorizontalScenario : Scenario
    {
        public static new string Description =>
            "Horizontal scrolling across wide cards reports the scroll offset through OnScroll.";

        [State]
        private Behavior<Vector2> Scroll { get; set; } = Vector2.zero;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Horizontal offset: {Scroll.Value.x:0}" },
                new View
                {
                    Width = 360f.Point(),
                    Height = 130f.Point(),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new ScrollView
                        {
                            ScrollHorizontal = true,
                            ScrollVertical = false,
                            BackgroundColor = new Color(0.1f, 0.12f, 0.14f),
                            BorderAll = 1f.Point(),
                            Color = Color.cyan,
                            Tooltip = "Scroll horizontally",
                            OnScroll = (Action<Vector2>)(v => Scroll = v),
                            Children = new WidgetList
                            {
                                new View
                                {
                                    FlexDirection = FlexDirections.Row,
                                    Width = 900f.Point(),
                                    Height = 80f.Point(),
                                    Children = new WidgetList(
                                        Enumerable
                                            .Range(1, 8)
                                            .Select(i => new View
                                            {
                                                Width = 100f.Point(),
                                                Height = 80f.Point(),
                                                MarginRight = 8f.Point(),
                                                BackgroundColor =
                                                    i % 2 == 0
                                                        ? new Color(0.2f, 0.24f, 0.28f)
                                                        : new Color(0.16f, 0.19f, 0.22f),
                                                Children = new WidgetList
                                                {
                                                    new Label
                                                    {
                                                        Content = $"Card {i}",
                                                        Width = 100f.Percent(),
                                                        Height = 100f.Percent(),
                                                    },
                                                },
                                            })
                                    ),
                                },
                            },
                        },
                    },
                },
            ];
    }
}
