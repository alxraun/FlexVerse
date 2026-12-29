// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;

namespace FlexVerse.Test.Explorer.Tests
{
    [Screen("Scenarios/Widgets/Native settings")]
    public partial class NativeSettings : Widget
    {
        [State]
        private Behavior<bool> Messages { get; set; } = true;

        [State]
        private Behavior<bool> Alerts { get; set; } = false;

        [State]
        private Behavior<int> Priority { get; set; } = 0;

        [State]
        private Behavior<float> Volume { get; set; } = 0.5f;

        private RadioRow PriorityRow(int index, string label) =>
            new RadioRow
            {
                Label = label,
                Checked = Priority.Value == index,
                OnValueChange = (Action<bool>)(_ => Priority = index),
            };

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Panel
                {
                    Width = 360.Point(),
                    PaddingAll = 16.Point(),
                    FlexDirection = FlexDirections.Column,
                    Children = new WidgetList
                    {
                        new DefLabelWithIcon { Def = ThingDefOf.Steel },
                        new ListSeparator { Content = "Notifications" },
                        new Label
                        {
                            Content = "Drag across the rows to toggle both.",
                            TextAlign = TextAnchor.UpperLeft,
                        },
                        new CheckboxRow
                        {
                            Label = "Messages",
                            Checked = Messages,
                            Paintable = true,
                            OnValueChange = (Action<bool>)(v => Messages = v),
                        },
                        new CheckboxRow
                        {
                            Label = "Alerts",
                            Checked = Alerts,
                            Paintable = true,
                            OnValueChange = (Action<bool>)(v => Alerts = v),
                        },
                        new ListSeparator { Content = "Priority" },
                        PriorityRow(0, "Normal"),
                        PriorityRow(1, "High"),
                        new PercentField
                        {
                            Label = "Volume",
                            Value = Volume,
                            OnValueChange = (Action<float>)(v => Volume = v),
                        },
                        new FillableBar { Value = Volume },
                    },
                },
            ];
    }
}
