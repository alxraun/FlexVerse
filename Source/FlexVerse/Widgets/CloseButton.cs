using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class CloseButton : Widget
    {
        [Prop]
        public Behavior<Action> OnClick { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public CloseButton()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                float size = Widgets.CloseButtonSize;
                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => width,
                    MeasureMode.AtMost => Mathf.Min(size, width),
                    _ => size,
                };
                float measuredHeight = heightMode switch
                {
                    MeasureMode.Exactly => height,
                    MeasureMode.AtMost => Mathf.Min(size, height),
                    _ => size,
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
            var oldColor = GUI.color;
            var oldEnabled = GUI.enabled;
            try
            {
                GUI.enabled = oldEnabled && !Disabled.Value;
                Color baseColor = Disabled.Value ? UnityEngine.Color.gray : UnityEngine.Color.white;
                Color hoverColor = Disabled.Value ? baseColor : GenUI.MouseoverColor;
                Widgets.ButtonImage(
                    calculatedRect,
                    TexButton.CloseXSmall,
                    baseColor,
                    hoverColor,
                    !Disabled.Value,
                    null
                );

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }
        }
    }
}
