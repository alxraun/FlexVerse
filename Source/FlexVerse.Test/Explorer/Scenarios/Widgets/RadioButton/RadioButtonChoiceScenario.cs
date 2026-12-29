// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class RadioButtonChoiceScenario : Scenario
    {
        public static new string Description =>
            "Three radios share owner state; clicking one proposes true and resets the others.";

        [State]
        private Behavior<int> Choice { get; set; } = 0;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Selected option: {Choice.Value}" },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    AlignItems = Align.Center,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new RadioButton
                        {
                            Checked = Choice.Value == 0,
                            Tooltip = "Choose option 0",
                            OnValueChange =
                                (Action<bool>)(
                                    v =>
                                    {
                                        if (v)
                                            Choice = 0;
                                    }
                                ),
                        },
                        new Label { Content = "  First", MarginRight = 12f.Point() },
                        new RadioButton
                        {
                            Checked = Choice.Value == 1,
                            Tooltip = "Choose option 1",
                            OnValueChange =
                                (Action<bool>)(
                                    v =>
                                    {
                                        if (v)
                                            Choice = 1;
                                    }
                                ),
                        },
                        new Label { Content = "  Second", MarginRight = 12f.Point() },
                        new RadioButton
                        {
                            Checked = Choice.Value == 2,
                            Tooltip = "Choose option 2",
                            OnValueChange =
                                (Action<bool>)(
                                    v =>
                                    {
                                        if (v)
                                            Choice = 2;
                                    }
                                ),
                        },
                        new Label { Content = "  Third" },
                    },
                },
                new Button
                {
                    Label = "Reset to first",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Choice.Target = 0),
                },
            ];
    }
}
