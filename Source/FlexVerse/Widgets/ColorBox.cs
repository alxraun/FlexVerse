using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ColorBox : Widget
    {
        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<Color> BoxColor { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<int> ColorSize { get; set; } = 22;

        [Prop]
        public Behavior<int> ColorPadding { get; set; } = 2;

        [Prop]
        public Behavior<Action<Color>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public ColorBox()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                float size = Mathf.Max(0f, ColorSize.Value + ColorPadding.Value * 2);

                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableWidth),
                    MeasureMode.AtMost => Mathf.Min(size, Mathf.Max(0f, availableWidth)),
                    _ => size,
                };

                float measuredHeight = heightMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableHeight),
                    MeasureMode.AtMost => Mathf.Min(size, Mathf.Max(0f, availableHeight)),
                    _ => size,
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

            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;
            try
            {
                if (Disabled.Value)
                {
                    GUI.enabled = false;
                    GUI.color = oldColor * UnityEngine.Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);
                }

                Color current = Color.Value;
                bool changed = Widgets.ColorBox(
                    calculatedRect,
                    ref current,
                    BoxColor.Value,
                    Mathf.Max(0, ColorSize.Value),
                    Mathf.Max(0, ColorPadding.Value)
                );
                if (changed)
                    ProposeValue(current);
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }
        }
    }
}
