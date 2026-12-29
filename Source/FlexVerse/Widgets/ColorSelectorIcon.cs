using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ColorSelectorIcon : Widget
    {
        [Prop]
        public Behavior<Texture> Icon { get; set; }

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<bool> DrawColor { get; set; } = false;

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        public ColorSelectorIcon()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                Texture icon = Icon.Value;
                float preferredWidth = 24f;
                float preferredHeight = 24f;
                if (icon != null && icon.width > 0 && icon.height > 0)
                {
                    preferredWidth = icon.width;
                    preferredHeight = icon.height;
                }

                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableWidth),
                    MeasureMode.AtMost => Mathf.Min(preferredWidth, Mathf.Max(0f, availableWidth)),
                    _ => preferredWidth,
                };

                float measuredHeight = heightMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableHeight),
                    MeasureMode.AtMost => Mathf.Min(
                        preferredHeight,
                        Mathf.Max(0f, availableHeight)
                    ),
                    _ => preferredHeight,
                };

                return new Size(measuredWidth, measuredHeight);
            };

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            var oldColor = GUI.color;
            try
            {
                Widgets.ColorSelectorIcon(calculatedRect, Icon.Value, Color.Value, DrawColor.Value);
            }
            finally
            {
                GUI.color = oldColor;
            }
        }
    }
}
