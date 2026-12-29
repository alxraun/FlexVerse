// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class NoneLabelDefaultScenario : Scenario
    {
        public static new string Description =>
            "Toggles between the localized default NoneBrackets content and a custom string.";

        [State]
        private Behavior<bool> Custom { get; set; } = false;

        private string CurrentText => Custom.Value ? "No matching settings" : null;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content = $"Showing: {(Custom.Value ? "custom content" : "localized default")}",
                },
                new View
                {
                    Width = 260f.Point(),
                    PaddingAll = 10f.Point(),
                    BackgroundColor = Color.gray,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList { new NoneLabel { Content = CurrentText } },
                },
                new Button
                {
                    Label = "Toggle default / custom",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Custom.Target = !Custom.Value),
                },
            ];
    }
}
