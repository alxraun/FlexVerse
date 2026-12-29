// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class PanelOptionScenario : Scenario
    {
        public static new string Description =>
            "Swaps Option and SelectedOption backgrounds between two side-by-side rows.";

        [State]
        private Behavior<bool> UseSelected { get; set; } = true;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Selected style: {UseSelected.Value}" },
                new Panel
                {
                    Width = 320f.Point(),
                    Height = 50f.Point(),
                    Kind = UseSelected.Value ? PanelKind.SelectedOption : PanelKind.Option,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Content = "Option panel A",
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                        },
                    },
                },
                new Panel
                {
                    Width = 320f.Point(),
                    Height = 50f.Point(),
                    Kind = UseSelected.Value ? PanelKind.Option : PanelKind.SelectedOption,
                    MarginTop = 4f.Point(),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Content = "Option panel B",
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                        },
                    },
                },
                new Button
                {
                    Label = "Switch selected style",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => UseSelected.Target = !UseSelected.Value),
                },
            ];
    }
}
