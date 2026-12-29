// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ThingIconStuffScenario : Scenario
    {
        public static new string Description =>
            "A stuffable knife ThingDef is recolored by swapping wood and steel stuff defs.";

        [State]
        private Behavior<bool> UseWood { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Stuff: {(UseWood.Value ? ThingDefOf.WoodLog : ThingDefOf.Steel).LabelCap}",
                },
                new ThingIcon
                {
                    Width = 56f.Point(),
                    Height = 56f.Point(),
                    ThingDef = ThingDefOf.MeleeWeapon_Knife,
                    StuffDef = UseWood.Value ? ThingDefOf.WoodLog : ThingDefOf.Steel,
                    Tooltip = "Knife icon recolored by StuffDef",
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
