// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class AtlasImageAtlasSwapScenario : Scenario
    {
        public static new string Description =>
            "Cycles real RimWorld nine-slice atlas textures at the same size.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly Texture2D[] Atlases =
        {
            Widgets.ButtonBGAtlas,
            Widgets.ButtonBGAtlasClick,
            Widgets.ButtonSubtleAtlas,
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Atlas texture {Index.Value + 1} of {Atlases.Length}",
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
                            TextureInstance = Atlases[Index.Value],
                        },
                    },
                },
                new Button
                {
                    Label = "Next atlas",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Atlases.Length),
                },
            ];
    }
}
