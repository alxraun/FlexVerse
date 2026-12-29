// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class InvisibleButtonClickScenario : Scenario
    {
        public static new string Description =>
            "An invisible button overlays a labeled box and reports click and drag events.";

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        [State]
        private Behavior<int> Drags { get; set; } = 0;

        [State]
        private Behavior<string> Status { get; set; } = "Ready";

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Status: {Status.Value}  Clicks: {Clicks.Value}  Drags: {Drags.Value}",
                },
                new View
                {
                    Width = 300f.Point(),
                    Height = 64f.Point(),
                    BackgroundColor = new Color(0.2f, 0.25f, 0.3f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Content = "Click or drag anywhere in this box",
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                        },
                        new InvisibleButton
                        {
                            PositionType = PositionTypes.Absolute,
                            PositionLeft = 0f.Point(),
                            PositionTop = 0f.Point(),
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            Tooltip = "InvisibleButton overlay",
                            OnClick = new Action(() =>
                            {
                                Clicks.Target = Clicks.Value + 1;
                                Status.Target = "Clicked";
                            }),
                            OnDrag = new Action(() =>
                            {
                                Drags.Target = Drags.Value + 1;
                                Status.Target = "Dragged";
                            }),
                        },
                    },
                },
                new Button
                {
                    Label = "Reset counters",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                    {
                        Clicks.Target = 0;
                        Drags.Target = 0;
                        Status.Target = "Ready";
                    }),
                },
            ];
    }
}
