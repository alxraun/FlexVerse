// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DefIconStuffScenario : Scenario
    {
        public static new string Description =>
            "A stuffable knife def is recolored by swapping between wood and steel stuff.";

        [State]
        private Behavior<bool> UseWood { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Stuff: {(UseWood.Value ? ThingDefOf.WoodLog : ThingDefOf.Steel).LabelCap}",
                },
                new DefIcon
                {
                    Width = 48f.Point(),
                    Height = 48f.Point(),
                    Def = ThingDefOf.MeleeWeapon_Knife,
                    StuffDef = UseWood.Value ? ThingDefOf.WoodLog : ThingDefOf.Steel,
                    Tooltip = "Knife icon color follows StuffDef",
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Swap stuff",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => UseWood.Target = !UseWood.Value),
                },
            ];
    }
}
