// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using RimWorld;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class HyperlinkWithIconDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled toggle dims the hyperlink row while its content remains visible.";

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Disabled: {IsDisabled.Value}" },
                new HyperlinkWithIcon
                {
                    Hyperlink = new Dialog_InfoCard.Hyperlink(ThingDefOf.Silver),
                    Content = "Silver hyperlink",
                    Disabled = IsDisabled,
                    MarginTop = 8f.Point(),
                },
                new Button
                {
                    Label = "Toggle disabled",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => IsDisabled.Target = !IsDisabled.Value),
                },
            ];
    }
}
