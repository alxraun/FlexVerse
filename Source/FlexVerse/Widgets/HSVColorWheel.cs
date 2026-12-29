using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class HSVColorWheel : Widget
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

        public HSVColorWheel()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                float preferredSize = 128f;
                if (Width.Value.unit == Unit.Point && Width.Value.value >= 0f)
                    preferredSize = Width.Value.value;
                else if (Height.Value.unit == Unit.Point && Height.Value.value >= 0f)
                    preferredSize = Height.Value.value;

                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableWidth),
                    MeasureMode.AtMost => Mathf.Min(preferredSize, Mathf.Max(0f, availableWidth)),
                    _ => preferredSize,
                };

                float measuredHeight = heightMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableHeight),
                    MeasureMode.AtMost => Mathf.Min(preferredSize, Mathf.Max(0f, availableHeight)),
                    _ => preferredSize,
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
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            float side = Mathf.Min(calculatedRect.width, calculatedRect.height);
            if (side <= 0f)
                return;

            Rect wheelRect = new(
                calculatedRect.x + (calculatedRect.width - side) / 2f,
                calculatedRect.y + (calculatedRect.height - side) / 2f,
                side,
                side
            );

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
                    GenUI.AbsorbClicksInRect(wheelRect);
                }

                Color current = Color.Value;
                bool dragging = _isDragging;
                string controlName = Engine.FocusManager.Register(this);
                Widgets.HSVColorWheel(
                    wheelRect,
                    ref current,
                    ref dragging,
                    ColorValueOverride.Value,
                    controlName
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
        }

        public override void OnUnmount()
        {
            _isDragging = false;
        }
    }
}
