using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class FillableBar : Widget
    {
        private const float DefaultHeight = 18f;
        private const float FillArrowWidth = 8f;
        private const float FillArrowGap = 2f;

        [Prop]
        public Behavior<float> Value { get; set; } = 0f;

        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<int> LabelWidth { get; set; } = 0;

        [Prop]
        public Behavior<int> ChangeRate { get; set; } = 0;

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        public FillableBar()
        {
            Width = 100.Percent();
            FlexShrink = 1;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
                new Size(
                    NativeControl.Constrain(80f, width, widthMode),
                    NativeControl.Constrain(DefaultHeight, height, heightMode)
                );

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            var oldFont = Text.Font;
            var oldAnchor = Text.Anchor;
            var oldWordWrap = Text.WordWrap;
            var oldColor = GUI.color;

            try
            {
                string label = Label.Value;
                float fill = Mathf.Clamp01(Value.Value);

                int changeRate = Mathf.Clamp(
                    ChangeRate.Value,
                    -Widgets.MaxFillableBarChangeRate,
                    Widgets.MaxFillableBarChangeRate
                );
                float arrowSpace =
                    changeRate != 0 ? FillArrowGap + FillArrowWidth * Mathf.Abs(changeRate) : 0f;

                float leftLabelWidth =
                    !string.IsNullOrEmpty(label) && LabelWidth.Value > 0
                        ? Mathf.Min(LabelWidth.Value, calculatedRect.width)
                        : 0f;

                Rect labelRect = new(
                    calculatedRect.x,
                    calculatedRect.y,
                    leftLabelWidth,
                    calculatedRect.height
                );

                Rect barRect = new(
                    calculatedRect.x + leftLabelWidth,
                    calculatedRect.y,
                    Mathf.Max(0f, calculatedRect.width - leftLabelWidth),
                    calculatedRect.height
                );

                if (changeRate > 0)
                {
                    barRect.width = Mathf.Max(0f, barRect.width - arrowSpace);
                }
                else if (changeRate < 0)
                {
                    float reserved = Mathf.Min(arrowSpace, barRect.width);
                    barRect.x += reserved;
                    barRect.width -= reserved;
                }

                Text.Font = GameFont.Small;
                Text.WordWrap = false;

                if (leftLabelWidth > 0f)
                {
                    Text.Anchor = TextAnchor.MiddleLeft;
                    Widgets.Label(labelRect, label);
                }

                if (barRect.width > 0f && barRect.height > 0f)
                {
                    Widgets.FillableBar(barRect, fill);

                    if (!string.IsNullOrEmpty(label) && leftLabelWidth <= 0f)
                    {
                        Text.Anchor = TextAnchor.MiddleCenter;
                        Widgets.Label(barRect, label);
                    }

                    if (changeRate != 0)
                        Widgets.FillableBarChangeArrows(barRect, changeRate);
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
