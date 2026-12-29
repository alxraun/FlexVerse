// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class AtlasImageDrawTopScenario : Scenario
    {
        public static new string Description =>
            "Toggles an atlas image top cap over a contrasting backdrop.";

        [State]
        private Behavior<bool> DrawTop { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"DrawTop: {DrawTop.Value} — toggle to compare atlas caps",
                    MarginBottom = 8f.Point(),
                },
                new View
                {
                    Width = 280f.Point(),
                    Height = 72f.Point(),
                    BackgroundColor = new Color(0.08f, 0.1f, 0.12f),
                    Children = new WidgetList
                    {
                        new AtlasImage
                        {
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            TextureInstance = Widgets.ButtonBGAtlas,
                            DrawTop = DrawTop,
                        },
                    },
                },
                new Button
                {
                    Label = "Toggle DrawTop",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => DrawTop.Target = !DrawTop.Value),
                },
            ];
    }
}
