// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class SubtleButtonProgressScenario : Scenario
    {
        public static new string Description =>
            "A progress-bar subtle button advances its owner progress on click.";

        [State]
        private Behavior<float> Progress { get; set; } = 0.3f;

        [State]
        private Behavior<bool> Highlight { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Progress: {Progress.Value:P0}" },
                new SubtleButton
                {
                    Label = "Download",
                    Tooltip = "Click to advance progress",
                    BarPercent = Progress,
                    Highlight = Highlight,
                    Color = Color.cyan,
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                        Progress.Target =
                            Progress.Value >= 1f ? 0f : Mathf.Min(1f, Progress.Value + 0.2f)
                    ),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Reset 30%",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Progress.Target = 0.3f),
                        },
                        new Button
                        {
                            Label = "Toggle highlight",
                            OnClick = new Action(() => Highlight.Target = !Highlight.Value),
                        },
                    },
                },
            ];
    }
}
