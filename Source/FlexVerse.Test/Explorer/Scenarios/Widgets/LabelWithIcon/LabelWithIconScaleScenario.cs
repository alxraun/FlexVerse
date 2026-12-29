// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LabelWithIconScaleScenario : Scenario
    {
        public static new string Description =>
            "Three buttons change the icon scale and show the current scale value.";

        [State]
        private Behavior<float> IconScaleValue { get; set; } = 1f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"IconScale: {IconScaleValue.Value:0.0}" },
                new LabelWithIcon
                {
                    Content = "Steel icon",
                    Icon = TexButton.Info,
                    IconScale = IconScaleValue,
                    Tooltip = "Scaling label icon",
                    MarginTop = 8f.Point(),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "0.75",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => IconScaleValue.Target = 0.75f),
                        },
                        new Button
                        {
                            Label = "1.0",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => IconScaleValue.Target = 1f),
                        },
                        new Button
                        {
                            Label = "1.5",
                            OnClick = new Action(() => IconScaleValue.Target = 1.5f),
                        },
                    },
                },
            ];
    }
}
