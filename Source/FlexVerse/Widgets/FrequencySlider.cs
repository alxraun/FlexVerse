using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class FrequencySlider : Widget
    {
        [Prop]
        public Behavior<float> Value { get; set; } = 1f;

        [Prop]
        public Behavior<float> MinValue { get; set; } = 0.1f;

        [Prop]
        public Behavior<float> MaxValue { get; set; } = 25f;

        [Prop]
        public Behavior<bool> RoundToInt { get; set; } = false;

        [Prop]
        public Behavior<Action<float>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public FrequencySlider()
        {
            Width = 100.Percent();
            FlexShrink = 1;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
                new Size(
                    NativeControl.Constrain(80f, width, widthMode),
                    NativeControl.Constrain(Widgets.RangeControlIdealHeight, height, heightMode)
                );

        internal void ProposeValue(float proposed)
        {
            if (!Disabled.Value && !Mathf.Approximately(proposed, Value.Value))
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;
            var oldFont = Text.Font;
            var oldAnchor = Text.Anchor;
            var oldWordWrap = Text.WordWrap;

            try
            {
                if (Disabled.Value)
                {
                    GUI.enabled = false;
                    GUI.color = oldColor * Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);
                }

                float proposed = Widgets.FrequencyHorizontalSlider(
                    calculatedRect,
                    Value.Value,
                    MinValue.Value,
                    MaxValue.Value,
                    RoundToInt.Value
                );
                ProposeValue(proposed);
            }
            finally
            {
                Text.Font = oldFont;
                Text.Anchor = oldAnchor;
                Text.WordWrap = oldWordWrap;
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }
        }
    }
}
