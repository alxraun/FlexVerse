using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ColorTemperatureBar : Widget
    {
        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<float?> ColorValueOverride { get; set; }

        [Prop]
        public Behavior<Action<Color>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        private bool _isDragging;

        public ColorTemperatureBar()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                float preferredWidth =
                    Width.Value.unit == Unit.Point && Width.Value.value >= 0f
                        ? Width.Value.value
                        : 250f;
                float preferredHeight =
                    Height.Value.unit == Unit.Point && Height.Value.value >= 0f
                        ? Height.Value.value
                        : 34f;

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

        internal void ProposeValue(Color proposed)
        {
            if (!Disabled.Value && !Color.Value.IndistinguishableFrom(proposed))
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;
            try
            {
                bool disabled = Disabled.Value;
                if (disabled)
                {
                    _isDragging = false;
                    GUI.enabled = false;
                    GUI.color = oldColor * UnityEngine.Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);
                }

                Color current = Color.Value;
                bool dragging = _isDragging;
                Widgets.ColorTemperatureBar(
                    calculatedRect,
                    ref current,
                    ref dragging,
                    ColorValueOverride.Value
                );
                if (disabled)
                {
                    _isDragging = false;
                }
                else
                {
                    _isDragging = dragging;
                    ProposeValue(current);
                }
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }

            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
        }

        public override void OnUnmount()
        {
            _isDragging = false;
        }
    }
}
