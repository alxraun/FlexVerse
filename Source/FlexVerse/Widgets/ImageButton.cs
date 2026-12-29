using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public enum ImageButtonMode
    {
        Normal,
        Fitted,
        WithBackground,
    }

    public partial class ImageButton : Widget
    {
        [Prop]
        public Behavior<Texture2D> Texture { get; set; }

        [Prop]
        public Behavior<Action> OnClick { get; set; }

        [Prop]
        public Behavior<Action> OnDrag { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<Color> MouseoverColor { get; set; } = GenUI.MouseoverColor;

        [Prop]
        public Behavior<ImageButtonMode> Mode { get; set; } = ImageButtonMode.Normal;

        public ImageButton()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                var texture = Texture.Value;
                float intrinsicWidth = texture != null && texture.width > 0 ? texture.width : 24f;
                float intrinsicHeight =
                    texture != null && texture.height > 0 ? texture.height : 24f;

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
                var texture = Texture.Value;
                if (texture != null)
                {
                    bool draggable = OnDrag.Value != null && !Disabled.Value;
                    Color baseColor = Disabled.Value
                        ? Color.Value * UnityEngine.Color.gray
                        : Color.Value;
                    Color hoverColor = Disabled.Value ? baseColor : MouseoverColor.Value;
                    switch (Mode.Value)
                    {
                        case ImageButtonMode.Fitted:
                            Widgets.ButtonImageFitted(
                                calculatedRect,
                                texture,
                                baseColor,
                                hoverColor
                            );
                            if (draggable)
                                InvokeDragIfDragged(
                                    Widgets.ButtonInvisibleDraggable(calculatedRect)
                                );
                            break;
                        case ImageButtonMode.WithBackground:
                            GUI.color = baseColor;
                            Widgets.ButtonImageWithBG(calculatedRect, texture);
                            if (draggable)
                                InvokeDragIfDragged(
                                    Widgets.ButtonInvisibleDraggable(calculatedRect)
                                );
                            break;
                        default:
                            if (draggable)
                                InvokeDragIfDragged(
                                    Widgets.ButtonImageDraggable(
                                        calculatedRect,
                                        texture,
                                        Color.Value,
                                        MouseoverColor.Value
                                    )
                                );
                            else
                                Widgets.ButtonImage(
                                    calculatedRect,
                                    texture,
                                    baseColor,
                                    hoverColor,
                                    !Disabled.Value
                                );
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }
        }

        private void InvokeDragIfDragged(Widgets.DraggableResult result)
        {
            if (result == Widgets.DraggableResult.Dragged)
                OnDrag.Value?.Invoke();
        }
    }
}
