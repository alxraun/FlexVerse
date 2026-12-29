using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class MultiCheckbox : Widget
    {
        [Prop]
        public Behavior<MultiCheckboxState> State { get; set; } = MultiCheckboxState.Off;

        [Prop]
        public Behavior<Action<MultiCheckboxState>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<bool> Paintable { get; set; } = false;

        public MultiCheckbox()
        {
            Width = Widgets.CheckboxSize.Point();
            Height = Widgets.CheckboxSize.Point();
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                float size = Widgets.CheckboxSize;
                return new Size(
                    NativeControl.Constrain(size, availableWidth, widthMode),
                    NativeControl.Constrain(size, availableHeight, heightMode)
                );
            };

        internal void ProposeState(MultiCheckboxState proposed)
        {
            if (!Disabled.Value && proposed != State.Value)
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;
            MultiCheckboxState proposed;
            try
            {
                if (Disabled.Value)
                {
                    GUI.enabled = false;
                    GUI.color = oldColor * Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);
                }

                proposed = Widgets.CheckboxMulti(
                    calculatedRect,
                    State.Value,
                    Paintable.Value && !Disabled.Value
                );
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }

            ProposeState(proposed);
        }
    }
}
