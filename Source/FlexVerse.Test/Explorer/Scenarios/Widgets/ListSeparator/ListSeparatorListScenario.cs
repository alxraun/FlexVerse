// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ListSeparatorListScenario : Scenario
    {
        public static new string Description =>
            "Toggles a separator between a heading and empty content inside a grouped panel.";

        [State]
        private Behavior<bool> ShowHeader { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Header visible: {ShowHeader.Value}" },
                new View
                {
                    Width = 320f.Point(),
                    PaddingAll = 8f.Point(),
                    BackgroundColor = new Color(0.14f, 0.16f, 0.18f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new ListSeparator
                        {
                            Content = ShowHeader.Value ? "Settings" : "",
                            Width = 100f.Percent(),
                        },
                        new Label
                        {
                            Content = "Option A",
                            TextAlign = TextAnchor.MiddleLeft,
                            Width = 100f.Percent(),
                        },
                        new Label
                        {
                            Content = "Option B",
                            TextAlign = TextAnchor.MiddleLeft,
                            Width = 100f.Percent(),
                        },
                    },
                },
                new Button
                {
                    Label = "Toggle separator content",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => ShowHeader.Target = !ShowHeader.Value),
                },
            ];
    }
}
