// parents: @.frostline/graph/m-explorer.xml
using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse;
using UnityEngine;
using Verse;

namespace FlexVerse.Test.Explorer.Tests
{
    public partial class PanelKindGalleryScenario : Scenario
    {
        public static new string Description =>
            "Buttons switch between all eight native PanelKind backgrounds around a label.";

        [State]
        private Behavior<PanelKind> Kind { get; set; } = PanelKind.Menu;

        public override IEnumerable<Widget> BuildRenderTree() =>
            [
                new Label { Content = $"PanelKind: {Kind.Value}" },
                new Panel
                {
                    Width = 320f.Point(),
                    Height = 90f.Point(),
                    Kind = Kind,
                    MarginTop = 8f.Point(),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Content = $"Panel: {Kind.Value}",
                            Width = 100f.Percent(),
                            Height = 100f.Percent(),
                        },
                    },
                },
                new View
                {
                    FlexDirection = FlexDirections.Row,
                    FlexWrap = Wrap.Wrap,
                    JustifyContent = Justify.Center,
                    Width = 520f.Point(),
                    MarginTop = 8f.Point(),
                    Children = new WidgetList(
                        Enum.GetValues(typeof(PanelKind))
                            .Cast<PanelKind>()
                            .Select(kind => new Button
                            {
                                Label = kind.ToString(),
                                MarginAll = 2f.Point(),
                                OnClick = new Action(() => Kind.Target = kind),
                            })
                    ),
                },
            ];
    }
}
