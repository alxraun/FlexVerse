// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class NoneLabelCycleScenario : Scenario
    {
        public static new string Description =>
            "Cycles custom none-state messages and shows the current index.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly string[] Texts = { "Nothing selected", "Empty slot", "No results" };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Custom text index: {Index.Value}" },
                new NoneLabel { Content = Texts[Index.Value], MarginTop = 8f.Point() },
                new Button
                {
                    Label = "Next text",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Texts.Length),
                },
            ];
    }
}
