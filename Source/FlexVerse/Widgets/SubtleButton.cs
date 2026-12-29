using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class SubtleButton : Widget
    {
        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<Action> OnClick { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<float> BarPercent { get; set; } = 0f;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<bool> Highlight { get; set; } = false;

        public SubtleButton()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                GameFont fontBefore = Text.Font;
                bool wordWrapBefore = Text.WordWrap;
                try
                {
                    Text.Font = GameFont.Small;
                    Text.WordWrap = false;
                    string label = Label.Value ?? "";
                    Vector2 textSize = Text.CalcSize(label);
                    float intrinsicWidth = Mathf.Max(24f, textSize.x + 16f);
                    float intrinsicHeight = 32f;

                    float measuredWidth = widthMode switch
                    {
                        MeasureMode.Exactly => width,
                        MeasureMode.AtMost => Mathf.Min(intrinsicWidth, width),
                        _ => intrinsicWidth,
                    };
                    float measuredHeight = heightMode switch
                    {
                        MeasureMode.Exactly => height,
                        MeasureMode.AtMost => Mathf.Min(intrinsicHeight, height),
                        _ => intrinsicHeight,
                    };

                    return new Size(Mathf.Max(0f, measuredWidth), Mathf.Max(0f, measuredHeight));
                }
                finally
                {
                    Text.Font = fontBefore;
                    Text.WordWrap = wordWrapBefore;
                }
            };

        public override void OnMouseUp(FlexEvent e)
        {
            if (!Disabled.Value)
                OnClick.Value?.Invoke();
            e.StopPropagation();
        }

        public override void OnGUI(Rect calculatedRect)
        {
            var oldColor = GUI.color;
            var oldEnabled = GUI.enabled;
            var oldFont = Text.Font;
            var oldAnchor = Text.Anchor;
            var oldWordWrap = Text.WordWrap;
            try
            {
                GUI.enabled = oldEnabled && !Disabled.Value;
                Text.Font = GameFont.Small;

                Color labelColor = Disabled.Value
                    ? Color.Value * UnityEngine.Color.gray
                    : Color.Value;
                Widgets.ButtonTextSubtle(
                    calculatedRect,
                    Label.Value ?? "",
                    BarPercent.Value,
                    labelColor: labelColor,
                    highlight: !Disabled.Value && Highlight.Value
                );

                if (Disabled.Value)
                    GenUI.AbsorbClicksInRect(calculatedRect);

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                GUI.color = oldColor;
                GUI.enabled = oldEnabled;
                Text.Font = oldFont;
                Text.Anchor = oldAnchor;
                Text.WordWrap = oldWordWrap;
            }
        }
    }
}
