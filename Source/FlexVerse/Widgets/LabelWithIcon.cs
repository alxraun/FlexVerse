using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class LabelWithIcon : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; } = string.Empty;

        [Prop]
        public Behavior<Texture2D> Icon { get; set; }

        [Prop]
        public Behavior<float> IconScale { get; set; } = 1f;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        public LabelWithIcon()
        {
            Height = GenUI.SmallIconSize.Point();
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
                    float rowHeight = GenUI.SmallIconSize;
                    float iconWidth =
                        Icon.Value != null ? Mathf.Min(Icon.Value.width, rowHeight) : 0f;
                    float textWidth = string.IsNullOrEmpty(content) ? 0f : Text.CalcSize(content).x;

                    return new Size(
                        NativeControl.Constrain(iconWidth + textWidth, availableWidth, widthMode),
                        NativeControl.Constrain(rowHeight, availableHeight, heightMode)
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
                Text.Anchor = TextAnchor.MiddleLeft;
                Text.WordWrap = false;
                GUI.color = oldColor * Color.Value;

                string content = Content.Value ?? string.Empty;
                Texture2D icon = Icon.Value;
                if (icon != null)
                    Widgets.LabelWithIcon(calculatedRect, content, icon, IconScale.Value);
                else if (!string.IsNullOrEmpty(content))
                    Widgets.Label(calculatedRect, content);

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
