// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class HighlightHoverScenario : Scenario
    {
        public static new string Description =>
            "Combines a clickable child row with Hover and Selected highlights toggled by owner state.";

        [State]
        private Behavior<bool> Selected { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Selected: {Selected.Value} — hover the row or use the buttons",
                },
                new Highlight
                {
                    Width = 340f.Point(),
                    Height = 56f.Point(),
                    Kind = Selected.Value ? HighlightKind.Selected : HighlightKind.Hover,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new View
                        {
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            OnClick = new Action(() => Selected.Target = !Selected.Value),
                            Children = new WidgetList
                            {
                                new Label
                                {
                                    Content = Selected.Value
                                        ? "Selected row"
                                        : "Hover me or click to select",
                                    Width = 100f.Percent(),
                                    Height = 100f.Percent(),
                                },
                            },
                        },
                    },
                },
                new Button
                {
                    Label = "Toggle selected",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Selected.Target = !Selected.Value),
                },
            ];
    }
}
