// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ImageResizeModeScenario : Scenario
    {
        public static new string Description =>
            "Cycles ScaleToFit, ScaleAndCrop and StretchToFill on a real RimWorld texture path.";

        [State]
        private Behavior<ImageResizeMode> Mode { get; set; } = ImageResizeMode.ScaleToFit;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"ResizeMode: {Mode.Value}" },
                new View
                {
                    Width = 220f.Point(),
                    Height = 140f.Point(),
                    BackgroundColor = new Color(0.15f, 0.18f, 0.22f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Image
                        {
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            TexturePath = "UI/Buttons/InfoButton",
                            ResizeMode = Mode,
                            Tooltip = "Real RimWorld UI texture",
                        },
                    },
                },
                new Button
                {
                    Label = "Next resize mode",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                        Mode.Target = (ImageResizeMode)(((int)Mode.Value + 1) % 3)
                    ),
                },
            ];
    }
}
