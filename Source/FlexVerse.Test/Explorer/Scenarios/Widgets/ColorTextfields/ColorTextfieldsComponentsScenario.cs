// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class ColorTextfieldsComponentsScenario : Scenario
    {
        public static new string Description =>
            "Switches visible components between RGB and HSV and toggles editability.";

        [State]
        private Behavior<Color> Selected { get; set; } = new Color(0.2f, 0.7f, 0.4f);

        [State]
        private Behavior<bool> HsvOnly { get; set; } = false;

        [State]
        private Behavior<bool> EditableFields { get; set; } = true;

        private Verse.Widgets.ColorComponents ActiveComponents =>
            HsvOnly.Value
                ? Verse.Widgets.ColorComponents.Hue
                    | Verse.Widgets.ColorComponents.Sat
                    | Verse.Widgets.ColorComponents.Value
                : Verse.Widgets.ColorComponents.Red
                    | Verse.Widgets.ColorComponents.Green
                    | Verse.Widgets.ColorComponents.Blue;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label
                {
                    Content =
                        $"Showing: {(HsvOnly.Value ? "HSV" : "RGB")}  Editable: {EditableFields.Value}",
                },
                new ColorTextfields
                {
                    Width = 240f.Point(),
                    Color = Selected,
                    Visible = ActiveComponents,
                    Editable = EditableFields.Value
                        ? ActiveComponents
                        : Verse.Widgets.ColorComponents.None,
                    Tooltip = "Visible and editable component subsets",
                    MarginTop = 8f.Point(),
                    OnValueChange = (Action<Color>)(v => Selected = v),
                },
                new View
                {
                    Width = 120f.Point(),
                    Height = 36f.Point(),
                    BackgroundColor = Selected,
                    MarginTop = 8f.Point(),
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Button
                        {
                            Label = "Toggle RGB / HSV",
                            MarginRight = 6f.Point(),
                            OnClick = new Action(() => HsvOnly.Target = !HsvOnly.Value),
                        },
                        new Button
                        {
                            Label = "Toggle editable",
                            OnClick = new Action(() =>
                                EditableFields.Target = !EditableFields.Value
                            ),
                        },
                    },
                },
            ];
    }
}
