// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class DropdownIconMenuScenario : Scenario
    {
        public static new string Description =>
            "Shows icons in the trigger and menu, a disabled option and an open counter.";

        [State]
        private Behavior<int> Choice { get; set; } = 1;

        [State]
        private Behavior<int> Opens { get; set; } = 0;

        [State]
        private Behavior<bool> IsDisabled { get; set; } = false;

        private static readonly DropdownOption<int>[] Options = new DropdownOption<int>[]
        {
            new DropdownOption<int>("Steel", 1, icon: TexButton.Info),
            new DropdownOption<int>("Silver", 2, icon: TexButton.Plus),
            new DropdownOption<int>("Locked option", 3, disabled: true, icon: TexButton.Minus),
            new DropdownOption<int>("Wood", 4, icon: TexButton.Copy),
        };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Choice: {Choice.Value}  Opens: {Opens.Value}  Disabled: {IsDisabled.Value}",
                },
                new Dropdown<int>
                {
                    Width = 240f.Point(),
                    Value = Choice,
                    Options = Options,
                    Icon = TexButton.Info,
                    IconColor = Color.cyan,
                    Tooltip = "Icon dropdown with a locked entry",
                    Paintable = true,
                    Disabled = IsDisabled,
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<int>)(v => Choice = v),
                    OnOpen = new Action(() => Opens.Target = Opens.Value + 1),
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
