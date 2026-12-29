using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public enum PanelKind
    {
        Menu,
        Window,
        Tutorial,
        Title,
        Option,
        SelectedOption,
        Button,
        Shadow,
    }

    public partial class Panel : Widget
    {
        [Prop]
        public Behavior<PanelKind> Kind { get; set; } = PanelKind.Menu;

        public override IEnumerable<Widget> BuildRenderTree() =>
            Children.Value ?? Enumerable.Empty<Widget>();

        public override void OnGUI(Rect rect)
        {
            switch (Kind.Value)
            {
                case PanelKind.Menu:
                    Widgets.DrawMenuSection(rect);
                    break;
                case PanelKind.Window:
                    Widgets.DrawWindowBackground(rect);
                    break;
                case PanelKind.Tutorial:
                    Widgets.DrawWindowBackgroundTutor(rect);
                    break;
                case PanelKind.Title:
                    Widgets.DrawTitleBG(rect);
                    break;
                case PanelKind.Option:
                case PanelKind.SelectedOption:
                    Widgets.DrawOptionBackground(rect, Kind.Value == PanelKind.SelectedOption);
                    break;
                case PanelKind.Button:
                    Widgets.DrawButtonGraphic(rect);
                    break;
                case PanelKind.Shadow:
                    Widgets.DrawShadowAround(rect);
                    break;
            }
        }
    }
}
