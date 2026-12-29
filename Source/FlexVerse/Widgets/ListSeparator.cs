using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ListSeparator : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; } = string.Empty;

        public ListSeparator()
        {
            Height = Widgets.ListSeparatorHeight.Point();
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                string content = Content.Value ?? string.Empty;
                GameFont oldFont = Text.Font;
                bool oldWordWrap = Text.WordWrap;
                try
                {
                    Text.Font = GameFont.Small;
                    Text.WordWrap = false;
                    float width = string.IsNullOrEmpty(content) ? 0f : Text.CalcSize(content).x;
                    return new Size(
                        NativeControl.Constrain(width, availableWidth, widthMode),
                        NativeControl.Constrain(
                            Widgets.ListSeparatorHeight,
                            availableHeight,
                            heightMode
                        )
                    );
                }
                finally
                {
                    Text.Font = oldFont;
                    Text.WordWrap = oldWordWrap;
                }
            };

        public override void OnGUI(Rect calculatedRect)
        {
            GameFont oldFont = Text.Font;
            TextAnchor oldAnchor = Text.Anchor;
            bool oldWordWrap = Text.WordWrap;
            Color oldColor = GUI.color;
            try
            {
                Text.Font = GameFont.Small;
                GUI.BeginGroup(calculatedRect);
                try
                {
                    float curY = 0f;
                    Widgets.ListSeparator(
                        ref curY,
                        calculatedRect.width,
                        Content.Value ?? string.Empty
                    );
                }
                finally
                {
                    GUI.EndGroup();
                }
            }
            finally
            {
                Text.Font = oldFont;
                Text.Anchor = oldAnchor;
                Text.WordWrap = oldWordWrap;
                GUI.color = oldColor;
            }
        }
    }
}
