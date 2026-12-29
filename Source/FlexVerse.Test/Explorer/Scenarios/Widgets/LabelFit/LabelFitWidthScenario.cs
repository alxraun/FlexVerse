// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class LabelFitWidthScenario : Scenario
    {
        public static new string Description =>
            "Buttons toggle the container width and label color around a fitted label.";

        [State]
        private Behavior<bool> Wide { get; set; } = false;

        [State]
        private Behavior<bool> Accent { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Box width: {(Wide.Value ? 320 : 130)}" },
                new View
                {
                    Width = (Wide.Value ? 320f : 130f).Point(),
                    Height = 30f.Point(),
                    BackgroundColor = Color.gray,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new LabelFit
                        {
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            Content = "Fit me into the available box",
                            Color = Accent.Value ? Color.yellow : Color.white,
                            Tooltip = "Resize with the buttons",
                        },
                    },
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Toggle width",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Wide.Target = !Wide.Value),
                        },
                        new Button
                        {
                            Label = "Toggle color",
                            OnClick = new Action(() => Accent.Target = !Accent.Value),
                        },
                    },
                },
            ];
    }
}
