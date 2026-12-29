// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DropdownSelectionScenario : Scenario
    {
        public static new string Description =>
            "Selecting an option in the native menu proposes a value accepted by the owner.";

        [State]
        private Behavior<string> Selected { get; set; } = "Steel";

        private static readonly DropdownOption<string>[] Choices = new DropdownOption<string>[]
        {
            new DropdownOption<string>("Steel", "Steel"),
            new DropdownOption<string>("Silver", "Silver"),
            new DropdownOption<string>("Wood", "Wood"),
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"Selected material: {Selected.Value}" },
                new Dropdown<string>
                {
                    Width = 240f.Point(),
                    Value = Selected,
                    Options = Choices,
                    Tooltip = "Open and choose a material",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<string>)(v => Selected = v),
                },
                new Button
                {
                    Label = "Select Silver",
                    MarginTop = 8f.Point(),
                    OnClick = new Action(() => Selected.Target = "Silver"),
                },
            ];
    }
}
