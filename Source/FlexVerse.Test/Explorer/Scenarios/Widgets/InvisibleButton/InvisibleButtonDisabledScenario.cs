// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class InvisibleButtonDisabledScenario : Scenario
    {
        public static new string Description =>
            "A disabled invisible button absorbs clicks over a visible box until re-enabled.";

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        [State]
        private Behavior<int> Clicks { get; set; } = 0;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Disabled: {IsDisabled.Value}  Clicks: {Clicks.Value}" },
                new View
                {
                    Width = 300f.Point(),
                    Height = 64f.Point(),
                    BackgroundColor = new Color(0.2f, 0.25f, 0.3f),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Content = "Disabled overlay absorbs clicks",
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                        },
                        new InvisibleButton
                        {
                            PositionType = PositionTypes.Absolute,
                            PositionLeft = 0f.Point(),
                            PositionTop = 0f.Point(),
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                            Disabled = IsDisabled,
                            DoMouseoverSound = false,
                            Tooltip = "Toggle disabled below",
                            OnClick = new Action(() => Clicks.Target = Clicks.Value + 1),
                        },
                    },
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
