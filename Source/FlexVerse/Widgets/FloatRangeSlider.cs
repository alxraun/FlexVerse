using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class FloatRangeSlider : Widget
    {
        private readonly int _id = NativeControl.NewRangeId();

        [Prop]
        public Behavior<FloatRange> Value { get; set; } = new FloatRange(0f, 1f);

        [Prop]
        public Behavior<float> MinValue { get; set; } = 0f;

        [Prop]
        public Behavior<float> MaxValue { get; set; } = 1f;

        [Prop]
        public Behavior<Action<FloatRange>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<bool> AllowTyping { get; set; } = false;

        public FloatRangeSlider()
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

        internal void ProposeValue(FloatRange proposed)
        {
            if (!Disabled.Value && proposed != Value.Value)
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

                var proposed = Value.Value;
                if (AllowTyping.Value)
                    Widgets.FloatRangeWithTypeIn(
                        calculatedRect,
                        _id,
                        ref proposed,
                        MinValue.Value,
                        MaxValue.Value
                    );
                else
                    Widgets.FloatRange(
                        calculatedRect,
                        _id,
                        ref proposed,
                        MinValue.Value,
                        MaxValue.Value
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
