// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class InfoCardButtonSwitchScenario : Scenario
    {
        public static new string Description =>
            "Buttons choose a real def for the info card button and toggle its disabled state.";

        [State]
        private Behavior<Def> Current { get; set; } = ThingDefOf.Steel;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Target: {Current.Value.LabelCap}  Disabled: {IsDisabled.Value}",
                },
                new InfoCardButton
                {
                    Def = Current,
                    Disabled = IsDisabled,
                    Tooltip = "Open the info card for the selected def",
                    MarginTop = 8f.Point(),
                },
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
                            Label = "Wood",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => Current.Target = ThingDefOf.WoodLog),
                        },
                        new Button
                        {
                            Label = "Toggle disabled",
                            MarginAll = 2f.Point(),
                            OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                        },
                    },
                },
            ];
    }
}
