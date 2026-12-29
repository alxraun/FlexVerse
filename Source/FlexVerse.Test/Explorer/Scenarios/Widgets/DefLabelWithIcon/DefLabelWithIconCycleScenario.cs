// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DefLabelWithIconCycleScenario : Scenario
    {
        public static new string Description =>
            "Cycles real defs so the icon and label pair changes on one mounted widget.";

        [State]
        private Behavior<int> Index { get; set; } = 0;

        private static readonly Def[] Items =
        {
            ThingDefOf.Steel,
            ThingDefOf.WoodLog,
            ThingDefOf.MealSimple,
            ThingDefOf.ComponentIndustrial,
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Shown: {Items[Index.Value].LabelCap}" },
                new DefLabelWithIcon { Def = Items[Index.Value], MarginTop = 8f.Point() },
                new Button
                {
                    Label = "Next def",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Index.Target = (Index.Value + 1) % Items.Length),
                },
            ];
    }
}
