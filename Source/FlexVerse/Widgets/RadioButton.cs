using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class RadioButton : Widget
    {
        [Prop]
        public Behavior<bool> Checked { get; set; }

        [Prop]
        public Behavior<Action<bool>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public RadioButton()
        {
            Width = Widgets.RadioButtonSize.Point();
            Height = Widgets.RadioButtonSize.Point();
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                float size = Widgets.RadioButtonSize;
                return new Size(
                    NativeControl.Constrain(size, availableWidth, widthMode),
                    NativeControl.Constrain(size, availableHeight, heightMode)
                );
            };

        internal void ProposeChecked(bool proposed)
        {
            if (!Disabled.Value && proposed != Checked.Value)
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;
            bool clicked;
            try
            {
                if (Disabled.Value)
                {
                    GUI.enabled = false;
                    GUI.color = oldColor * Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);
                }

                clicked = Widgets.RadioButton(
                    new Vector2(calculatedRect.x, calculatedRect.y),
                    Checked.Value,
                    Disabled.Value
                );
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }

            if (clicked)
                ProposeChecked(true);
        }
    }
}
