// parents: @.frostline/graph/m-label-widget.xml

using System.Globalization;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public enum TextTransformMode
    {
        None,
        Uppercase,
        Lowercase,
        Capitalize,
    }

    public enum TextOverflowMode
    {
        Clip,
        Ellipsis,
    }

    public partial class Label : Widget
    {
        private static readonly GUIContent MeasureContent = new GUIContent();

        [Prop]
        public Behavior<string> Content { get; set; }

        [Prop]
        public Behavior<TextTransformMode> TextTransform { get; set; } = TextTransformMode.None;

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> AutoTooltip { get; set; } = false;

        [Prop]
        public Behavior<bool> TextWrap { get; set; } = true;

        [Prop]
        public Behavior<TextOverflowMode> TextOverflow { get; set; } = TextOverflowMode.Clip;

        [Prop]
        public Behavior<TextAnchor> TextAlign { get; set; } = TextAnchor.MiddleCenter;

        [Prop]
        public Behavior<GameFont> Font { get; set; } = GameFont.Small;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<bool> AutoFit { get; set; } = false;

        public Label()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                string transformedContent = ApplyTextTransform(Content.Value, TextTransform.Value);

                if (string.IsNullOrEmpty(transformedContent))
                    return new Size(
                        ConstrainMeasurement(0f, width, widthMode),
                        ConstrainMeasurement(0f, height, heightMode)
                    );

                GameFont fontBefore = Text.Font;
                bool wordWrapBefore = Text.WordWrap;
                try
                {
                    Text.Font = Font.Value;
                    Text.WordWrap = false;
                    MeasureContent.text = transformedContent;
                    Vector2 naturalSize = Text.CurFontStyle.CalcSize(MeasureContent);
                    float measuredWidth = ConstrainMeasurement(naturalSize.x, width, widthMode);
                    float measuredHeight = naturalSize.y;

                    if (!AutoFit.Value && TextWrap.Value && widthMode != MeasureMode.Undefined)
                    {
                        Text.WordWrap = true;
                        measuredHeight =
                            measuredWidth > 0f
                                ? Text.CurFontStyle.CalcHeight(MeasureContent, measuredWidth)
                                : 0f;
                    }

                    return new Size(
                        measuredWidth,
                        ConstrainMeasurement(measuredHeight, height, heightMode)
                    );
                }
                finally
                {
                    Text.Font = fontBefore;
                    Text.WordWrap = wordWrapBefore;
                }
            };

        private static float ConstrainMeasurement(float natural, float available, MeasureMode mode)
        {
            return mode switch
            {
                MeasureMode.Exactly => Mathf.Max(0f, available),
                MeasureMode.AtMost => Mathf.Min(natural, Mathf.Max(0f, available)),
                _ => natural,
            };
        }

        private Rect GetTextRect(Rect rect)
        {
            Node node = Engine.GetNode(this);
            float left = node.LayoutGetPadding(Edge.Left) + node.LayoutGetBorder(Edge.Left);
            float top = node.LayoutGetPadding(Edge.Top) + node.LayoutGetBorder(Edge.Top);
            float right = node.LayoutGetPadding(Edge.Right) + node.LayoutGetBorder(Edge.Right);
            float bottom = node.LayoutGetPadding(Edge.Bottom) + node.LayoutGetBorder(Edge.Bottom);
            return new Rect(
                rect.x + left,
                rect.y + top,
                Mathf.Max(0f, rect.width - left - right),
                Mathf.Max(0f, rect.height - top - bottom)
            );
        }

        public override void OnGUI(Rect calculatedRect)
        {
            string transformedContent = ApplyTextTransform(Content.Value, TextTransform.Value);

            var originalGuiColor = GUI.color;
            var originalFont = Text.Font;
            var originalAnchor = Text.Anchor;
            var originalWordWrap = Text.WordWrap;

            try
            {
                GUI.color = originalGuiColor * Color.Value;
                Text.Font = Font.Value;
                Text.Anchor = TextAlign.Value;
                Text.WordWrap = TextWrap.Value && !AutoFit.Value;

                Rect textRect = GetTextRect(calculatedRect);
                string visibleContent = transformedContent;
                if (AutoFit.Value)
                {
                    while (
                        Text.Font > GameFont.Tiny
                        && Text.CalcSize(transformedContent).x > textRect.width
                    )
                        Text.Font--;
                }
                bool useEllipsis =
                    !Text.WordWrap
                    && (AutoFit.Value || TextOverflow.Value == TextOverflowMode.Ellipsis);
                if (useEllipsis && !string.IsNullOrEmpty(transformedContent))
                {
                    visibleContent = Text.ClampTextWithEllipsis(textRect, transformedContent);
                }

                bool isElided = visibleContent != transformedContent;

                if (
                    !string.IsNullOrEmpty(visibleContent)
                    && textRect.width > 0f
                    && textRect.height > 0f
                )
                {
                    GUI.BeginGroup(textRect);
                    try
                    {
                        Widgets.Label(
                            new Rect(0f, 0f, textRect.width, textRect.height),
                            visibleContent
                        );
                    }
                    finally
                    {
                        GUI.EndGroup();
                    }
                }

                string tooltip = Tooltip.Value;
                if (string.IsNullOrEmpty(tooltip) && AutoTooltip.Value && isElided)
                    tooltip = transformedContent;
                if (!string.IsNullOrEmpty(tooltip))
                    TooltipHandler.TipRegion(calculatedRect, tooltip);
            }
            finally
            {
                GUI.color = originalGuiColor;
                Text.Font = originalFont;
                Text.Anchor = originalAnchor;
                Text.WordWrap = originalWordWrap;
            }
        }

        private static string ApplyTextTransform(string content, TextTransformMode mode)
        {
            if (string.IsNullOrEmpty(content) || mode == TextTransformMode.None)
            {
                return content;
            }

            return mode switch
            {
                TextTransformMode.Uppercase => content.ToUpper(),
                TextTransformMode.Lowercase => content.ToLower(),
                TextTransformMode.Capitalize => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                    content.ToLower()
                ),
                _ => content,
            };
        }
    }
}
