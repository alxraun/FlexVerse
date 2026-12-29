// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class HyperlinkWithIconDefScenario : Scenario
    {
        public static new string Description =>
            "Buttons switch between real defs while the hyperlink row previews icon and label at the main menu.";

        [State]
        private Behavior<Def> Current { get; set; } = ThingDefOf.Steel;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Inspecting: {Current.Value.LabelCap}" },
                new HyperlinkWithIcon
                {
                    Hyperlink = new Dialog_InfoCard.Hyperlink(Current.Value),
                    Content = $"Open {Current.Value.LabelCap} info",
                    MarginTop = 8f.Point(),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Steel",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.Steel),
                        },
                        new Button
                        {
                            Label = "Silver",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.Silver),
                        },
                        new Button
                        {
                            Label = "Wood",
                            OnClick = new Action(() => Current.Target = ThingDefOf.WoodLog),
                        },
                    },
                },
            ];
    }
}
