using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class BackButton : Widget
    {
        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<Action> OnClick { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public BackButton()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                GameFont fontBefore = Text.Font;
                bool wordWrapBefore = Text.WordWrap;
                try
                {
                    Text.Font = GameFont.Small;
                    Text.WordWrap = false;
                    Vector2 textSize = Text.CalcSize(ResolveLabel());
                    float intrinsicWidth = Mathf.Max(Widgets.BackButtonWidth, textSize.x + 16f);
                    float intrinsicHeight = Widgets.BackButtonHeight;

                    float measuredWidth = widthMode switch
                    {
                        MeasureMode.Exactly => width,
                        MeasureMode.AtMost => Mathf.Min(intrinsicWidth, width),
                        _ => intrinsicWidth,
                    };
                    float measuredHeight = heightMode switch
                    {
                        MeasureMode.Exactly => height,
                        MeasureMode.AtMost => Mathf.Min(intrinsicHeight, height),
                        _ => intrinsicHeight,
                    };

                    return new Size(Mathf.Max(0f, measuredWidth), Mathf.Max(0f, measuredHeight));
                }
                finally
                {
                    Text.Font = fontBefore;
                    Text.WordWrap = wordWrapBefore;
                }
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
            var oldFont = Text.Font;
            try
            {
                Text.Font = GameFont.Small;
                Widgets.ButtonText(
                    calculatedRect,
                    ResolveLabel(),
                    true,
                    !Disabled.Value,
                    !Disabled.Value
                );

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                GUI.color = oldColor;
                Text.Font = oldFont;
            }
        }

        private string ResolveLabel()
        {
            string label = Label.Value;
            return string.IsNullOrEmpty(label) ? "Back".Translate() : label;
        }
    }
}
