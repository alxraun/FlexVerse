using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ScrollableLabel : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; } = string.Empty;

        [Prop]
        public Behavior<bool> LongText { get; set; } = false;

        private Vector2 scrollPosition;

        public ScrollableLabel()
        {
            Height = 120.Point();
        }

        public override void OnGUI(Rect rect)
        {
            Widgets.LabelScrollable(
                rect,
                Content.Value,
                ref scrollPosition,
                longLabel: LongText.Value
            );
        }
    }
}
