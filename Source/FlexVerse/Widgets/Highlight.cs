using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public enum HighlightKind
    {
        Hover,
        Normal,
        Light,
        Strong,
        Selected,
        Text,
        Alternate,
    }

    public partial class Highlight : Widget
    {
        [Prop]
        public Behavior<HighlightKind> Kind { get; set; } = HighlightKind.Hover;

        public override IEnumerable<Widget> BuildRenderTree() =>
            Children.Value ?? Enumerable.Empty<Widget>();

        public override void OnGUI(Rect rect)
        {
            switch (Kind.Value)
            {
                case HighlightKind.Hover:
                    Widgets.DrawHighlightIfMouseover(rect);
                    break;
                case HighlightKind.Normal:
                    Widgets.DrawHighlight(rect);
                    break;
                case HighlightKind.Light:
                    Widgets.DrawLightHighlight(rect);
                    break;
                case HighlightKind.Strong:
                    Widgets.DrawStrongHighlight(rect);
                    break;
                case HighlightKind.Selected:
                    Widgets.DrawHighlightSelected(rect);
                    break;
                case HighlightKind.Text:
                    Widgets.DrawTextHighlight(rect);
                    break;
                case HighlightKind.Alternate:
                    Widgets.DrawAltRect(rect);
                    break;
            }
        }
    }
}
