// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class TextureRegionSwapScenario : Scenario
    {
        public static new string Description =>
            "Swaps top and bottom UV halves of a real texture between two adjacent views.";

        [State]
        private Behavior<bool> Swapped { get; set; } = false;

        private static readonly Texture2D Wheel = ContentFinder<Texture2D>.Get(
            "UI/Widgets/HSVColorWheel",
            true
        );

        private Rect TopHalf => new Rect(0f, 0.5f, 1f, 0.5f);

        private Rect BottomHalf => new Rect(0f, 0f, 1f, 0.5f);

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Swapped: {Swapped.Value}" },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new TextureRegion
                        {
                            Width = 140f.Point(),
                            Height = 140f.Point(),
                            TextureInstance = Wheel,
                            UV = Swapped.Value ? TopHalf : BottomHalf,
                        },
                        new TextureRegion
                        {
                            Width = 140f.Point(),
                            Height = 140f.Point(),
                            MarginLeft = 8f.Point(),
                            TextureInstance = Wheel,
                            UV = Swapped.Value ? BottomHalf : TopHalf,
                        },
                    },
                },
                new Button
                {
                    Label = "Swap texture halves",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Swapped.Target = !Swapped.Value),
                },
            ];
    }
}
