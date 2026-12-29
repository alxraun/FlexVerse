using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class DraggableButton : Widget
    {
        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<Action> OnClick { get; set; }

        [Prop]
        public Behavior<Action> OnDrag { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> DrawButtonBackground { get; set; } = true;

        [Prop]
        public Behavior<bool> DoMouseoverSound { get; set; } = false;

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<GameFont> Font { get; set; } = GameFont.Small;

        [Prop]
        public Behavior<TextAnchor> TextAlign { get; set; } = TextAnchor.MiddleCenter;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        public DraggableButton()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                string label = Label.Value ?? "";
                if (string.IsNullOrEmpty(label))
                {
                    const float defaultSize = 24f;
                    float measuredWidth = widthMode switch
                    {
                        MeasureMode.Exactly => width,
                        MeasureMode.AtMost => Mathf.Min(defaultSize, width),
                        _ => defaultSize,
                    };
                    float measuredHeight = heightMode switch
                    {
                        MeasureMode.Exactly => height,
                        MeasureMode.AtMost => Mathf.Min(defaultSize, height),
                        _ => defaultSize,
                    };
                    return new Size(Mathf.Max(0f, measuredWidth), Mathf.Max(0f, measuredHeight));
                }

                GameFont fontBefore = Text.Font;
                TextAnchor anchorBefore = Text.Anchor;
                bool wordWrapBefore = Text.WordWrap;
                try
                {
                    Text.Font = Font.Value;
                    Text.Anchor = TextAlign.Value;
                    Text.WordWrap = false;

                    Vector2 textSize = Text.CalcSize(label);
                    float intrinsicWidth = textSize.x + 8f;
                    float intrinsicHeight = Mathf.Max(24f, textSize.y + 4f);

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
                    Text.Anchor = anchorBefore;
                    Text.WordWrap = wordWrapBefore;
                }
            };

        public override void OnMouseUp(FlexEvent e)
        {
            e.StopPropagation();
        }

        public override void OnGUI(Rect calculatedRect)
        {
            var oldColor = GUI.color;
            var oldFont = Text.Font;
            var oldAnchor = Text.Anchor;
            var oldWordWrap = Text.WordWrap;
            try
            {
                GUI.color = oldColor * Color.Value;
                Text.Font = Font.Value;
                Text.Anchor = TextAlign.Value;
                Text.WordWrap = false;

                var result = Widgets.ButtonTextDraggable(
                    calculatedRect,
                    Label.Value ?? "",
                    DrawButtonBackground.Value,
                    !Disabled.Value && DoMouseoverSound.Value,
                    !Disabled.Value,
                    TextAlign.Value
                );
                if (!Disabled.Value)
                    DispatchResult(result);

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                GUI.color = oldColor;
                Text.Font = oldFont;
                Text.Anchor = oldAnchor;
                Text.WordWrap = oldWordWrap;
            }
        }

        private void DispatchResult(Widgets.DraggableResult result)
        {
            switch (result)
            {
                case Widgets.DraggableResult.Dragged:
                    OnDrag.Value?.Invoke();
                    break;
                case Widgets.DraggableResult.Pressed:
                case Widgets.DraggableResult.DraggedThenPressed:
                    OnClick.Value?.Invoke();
                    break;
            }
        }
    }
}
