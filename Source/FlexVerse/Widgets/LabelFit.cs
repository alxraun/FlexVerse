using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class LabelFit : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; } = string.Empty;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        public LabelFit()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                string content = Content.Value ?? string.Empty;
                if (string.IsNullOrEmpty(content))
                    return new Size(
                        NativeControl.Constrain(0f, availableWidth, widthMode),
                        NativeControl.Constrain(0f, availableHeight, heightMode)
                    );

                GameFont oldFont = Text.Font;
                bool oldWordWrap = Text.WordWrap;
                try
                {
                    Text.Font = GameFont.Small;
                    Text.WordWrap = false;
                    Vector2 size = Text.CalcSize(content);
                    return new Size(
                        NativeControl.Constrain(size.x, availableWidth, widthMode),
                        NativeControl.Constrain(size.y, availableHeight, heightMode)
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
                Text.Anchor = TextAnchor.MiddleLeft;
                Text.WordWrap = false;
                GUI.color = oldColor * Color.Value;
                Widgets.LabelFit(calculatedRect, Content.Value ?? string.Empty);

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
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
