// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ScrollViewVerticalScenario : Scenario
    {
        public static new string Description =>
            "Wheel-scrolling twelve rows reports the accepted scroll offset through OnScroll.";

        [State]
        private Behavior<Vector2> Scroll { get; set; } = Vector2.zero;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Scroll offset Y: {Scroll.Value.y:0}" },
                new View
                {
                    Width = 340f.Point(),
                    Height = 200f.Point(),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new ScrollView
                        {
                            BackgroundColor = new Color(0.1f, 0.12f, 0.14f),
                            BorderAll = 1f.Point(),
                            Color = Color.gray,
                            Tooltip = "Wheel to scroll vertically",
                            OnScroll = (Action<Vector2>)(v => Scroll = v),
                            Children = new WidgetList(
                                Enumerable
                                    .Range(1, 12)
                                    .Select(i => new View
                                    {
                                        Width = 100f.Percent(),
                                        Height = 32f.Point(),
                                        MarginBottom = 4f.Point(),
                                        BackgroundColor =
                                            i % 2 == 0
                                                ? new Color(0.2f, 0.24f, 0.28f)
                                                : new Color(0.16f, 0.19f, 0.22f),
                                        Children = new WidgetList
                                        {
                                            new Label
                                            {
                                                Content = $"Row {i}",
                                                Width = 100f.Percent(),
                                                Height = 100f.Percent(),
                                            },
                                        },
                                    })
                            ),
                        },
                    },
                },
            ];
    }
}
