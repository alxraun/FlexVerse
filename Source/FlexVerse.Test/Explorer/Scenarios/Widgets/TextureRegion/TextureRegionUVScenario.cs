// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class TextureRegionUVScenario : Scenario
    {
        public static new string Description =>
            "Cycles four UV regions of the real color wheel texture to show partial drawing.";

        [State]
        private Behavior<int> Preset { get; set; } = 0;

        private static readonly Texture2D Wheel = ContentFinder<Texture2D>.Get(
            "UI/Widgets/HSVColorWheel",
            true
        );

        private static readonly Rect[] Regions =
        {
            new Rect(0f, 0f, 1f, 1f),
            new Rect(0f, 0f, 0.5f, 0.5f),
            new Rect(0.25f, 0.25f, 0.5f, 0.5f),
            new Rect(0.5f, 0.5f, 0.5f, 0.5f),
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"UV preset: {Preset.Value} (0 full, 1 top-left, 2 center, 3 bottom-right)",
                },
                new View
                {
                    Width = 184f.Point(),
                    Height = 184f.Point(),
                    BackgroundColor = new Color(0.08f, 0.1f, 0.12f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new TextureRegion
                        {
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            TextureInstance = Wheel,
                            UV = Regions[Preset.Value],
                        },
                    },
                },
                new Button
                {
                    Label = "Next UV region",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Preset.Target = (Preset.Value + 1) % Regions.Length),
                },
            ];
    }
}
