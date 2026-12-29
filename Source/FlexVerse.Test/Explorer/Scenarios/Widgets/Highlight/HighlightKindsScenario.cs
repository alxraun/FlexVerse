// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class HighlightKindsScenario : Scenario
    {
        public static new string Description =>
            "Cycles all seven native RimWorld highlight kinds on a fixed sample row.";

        [State]
        private Behavior<HighlightKind> Kind { get; set; } = HighlightKind.Hover;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Kind: {Kind.Value}" },
                new Highlight
                {
                    Width = 340f.Point(),
                    Height = 56f.Point(),
                    Kind = Kind,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Content = $"Highlight: {Kind.Value}",
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                        },
                    },
                },
                new Button
                {
                    Label = "Next highlight kind",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() =>
                        Kind.Target = (HighlightKind)(((int)Kind.Value + 1) % 7)
                    ),
                },
            ];
    }
}
