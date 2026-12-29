// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class InfoCardButtonClickScenario : Scenario
    {
        public static new string Description =>
            "Clicking the info button opens the native card and updates the owner counter.";

        [State]
        private Behavior<int> Opens { get; set; } = 0;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Info card opened: {Opens.Value} time(s)" },
                new InfoCardButton
                {
                    Def = ThingDefOf.Steel,
                    Tooltip = "Open the steel info card",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Opens.Target = Opens.Value + 1),
                },
                new Button
                {
                    Label = "Reset counter",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Opens.Target = 0),
                },
            ];
    }
}
