// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DefIconCycleScenario : Scenario
    {
        public static new string Description =>
            "Cycles real core item defs and shows each label beside its icon.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly Def[] Icons =
        {
            ThingDefOf.Steel,
            ThingDefOf.WoodLog,
            ThingDefOf.Silver,
            ThingDefOf.ComponentIndustrial,
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Def: {Icons[Index.Value].LabelCap}" },
                new DefIcon
                {
                    Width = 48f.Point(),
                    Height = 48f.Point(),
                    Def = Icons[Index.Value],
                    Tooltip = $"DefIcon for {Icons[Index.Value].LabelCap}",
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Next def",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Icons.Length),
                },
            ];
    }
}
