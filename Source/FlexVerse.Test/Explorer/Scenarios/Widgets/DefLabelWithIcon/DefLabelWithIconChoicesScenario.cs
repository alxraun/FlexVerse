// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DefLabelWithIconChoicesScenario : Scenario
    {
        public static new string Description =>
            "Four choice buttons assign the owner def and the row above updates.";

        [State]
        private Behavior<Def> Current { get; set; } = ThingDefOf.Steel;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Current def: {Current.Value.LabelCap}" },
                new DefLabelWithIcon { Def = Current, MarginTop = 8f.Point() },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    FlexWrap = Wrap.Wrap,
                    JustifyContent = Justify.Center,
                    Width = 420f.Point(),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Steel",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.Steel),
                        },
                        new Button
                        {
                            Label = "Silver",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.Silver),
                        },
                        new Button
                        {
                            Label = "Gold",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.Gold),
                        },
                        new Button
                        {
                            Label = "Cloth",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.Cloth),
                        },
                    },
                },
            ];
    }
}
