using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class InvisibleButton : Widget
    {
        [Prop]
        public Behavior<Action> OnClick { get; set; }

        [Prop]
        public Behavior<Action> OnDrag { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<bool> DoMouseoverSound { get; set; } = true;

        public InvisibleButton()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                const float intrinsicSize = 24f;
                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => width,
                    MeasureMode.AtMost => Mathf.Min(intrinsicSize, width),
                    _ => intrinsicSize,
                };
                float measuredHeight = heightMode switch
                {
                    MeasureMode.Exactly => height,
                    MeasureMode.AtMost => Mathf.Min(intrinsicSize, height),
                    _ => intrinsicSize,
                };

                return new Size(Mathf.Max(0f, measuredWidth), Mathf.Max(0f, measuredHeight));
            };

        public override void OnMouseUp(FlexEvent e)
        {
            if (!Disabled.Value)
                OnClick.Value?.Invoke();
            e.StopPropagation();
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (Disabled.Value)
                GenUI.AbsorbClicksInRect(calculatedRect);
            else if (OnDrag.Value != null)
            {
                var result = Widgets.ButtonInvisibleDraggable(
                    calculatedRect,
                    DoMouseoverSound.Value
                );
                if (result == Widgets.DraggableResult.Dragged)
                    OnDrag.Value?.Invoke();
            }
            else
                Widgets.ButtonInvisible(calculatedRect, DoMouseoverSound.Value);

            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
        }
    }
}
