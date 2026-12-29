// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ThingIconDefScenario : Scenario
    {
        public static new string Description =>
            "Buttons choose real core ThingDefs while the icon and label update together.";

        [State]
        private Behavior<ThingDef> Current { get; set; } = ThingDefOf.Steel;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Def: {Current.Value.LabelCap}" },
                new ThingIcon
                {
                    Width = 56f.Point(),
                    Height = 56f.Point(),
                    ThingDef = Current,
                    Tooltip = "Thing icon from ThingDef",
                    MarginTop = 8f.Point(),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    FlexWrap = Wrap.Wrap,
                    JustifyContent = Justify.Center,
                    Width = 460f.Point(),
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
                            Label = "Meal",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.MealSimple),
                        },
                        new Button
                        {
                            Label = "Component",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() =>
                                Current.Target = ThingDefOf.ComponentIndustrial
                            ),
                        },
                    },
                },
            ];
    }
}
