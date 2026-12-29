using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class LongLabel : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; } = string.Empty;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        public LongLabel()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                string content = Content.Value ?? string.Empty;
                if (string.IsNullOrEmpty(content))
                    return new Size(
                        NativeControl.Constrain(0f, availableWidth, widthMode),
                        NativeControl.Constrain(0f, availableHeight, heightMode)
                    );

                GameFont oldFont = Text.Font;
                bool oldWordWrap = Text.WordWrap;
                try
                {
                    Text.Font = GameFont.Small;
                    Text.WordWrap = false;
                    Vector2 naturalSize = Text.CalcSize(content);
                    float measuredWidth = NativeControl.Constrain(
                        naturalSize.x,
                        availableWidth,
                        widthMode
                    );
                    float measuredHeight;
                    if (widthMode == MeasureMode.Undefined || measuredWidth <= 0f)
                    {
                        measuredHeight = naturalSize.y;
                    }
                    else
                    {
                        Text.WordWrap = true;
                        measuredHeight = CalculateHeight(content, measuredWidth);
                    }

                    return new Size(
                        measuredWidth,
                        NativeControl.Constrain(measuredHeight, availableHeight, heightMode)
                    );
                }
                finally
                {
                    Text.Font = oldFont;
                    Text.WordWrap = oldWordWrap;
                }
            };

        private static float CalculateHeight(string label, float width)
        {
            if (label.Length < 2500)
                return Text.CalcHeight(label, width);

            int lineCount = 0;
            int lastSplit = -1;
            bool hasSegment = false;
            float height = 0f;
            for (int i = 0; i < label.Length; i++)
            {
                if (label[i] != '\n')
                    continue;

                lineCount++;
                if (lineCount >= 50)
                {
                    string segment = label.Substring(lastSplit + 1, i - lastSplit - 1);
                    lastSplit = i;
                    lineCount = 0;
                    if (hasSegment)
                        height += Text.SpaceBetweenLines;
                    height += Text.CalcHeight(segment, width);
                    hasSegment = true;
                }
            }

            if (lastSplit != label.Length - 1)
            {
                if (hasSegment)
                    height += Text.SpaceBetweenLines;
                height += Text.CalcHeight(label.Substring(lastSplit + 1), width);
            }

            return height;
        }

        public override void OnGUI(Rect calculatedRect)
        {
            string content = Content.Value ?? string.Empty;
            if (string.IsNullOrEmpty(content))
                return;

            GameFont oldFont = Text.Font;
            TextAnchor oldAnchor = Text.Anchor;
            bool oldWordWrap = Text.WordWrap;
            Color oldColor = GUI.color;
            try
            {
                Text.Font = GameFont.Small;
                Text.Anchor = TextAnchor.UpperLeft;
                Text.WordWrap = true;
                GUI.color = oldColor * Color.Value;

                GUI.BeginGroup(calculatedRect);
                try
                {
                    float curY = 0f;
                    Widgets.LongLabel(0f, calculatedRect.width, content, ref curY);
                }
                finally
                {
                    GUI.EndGroup();
                }

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                Text.Font = oldFont;
                Text.Anchor = oldAnchor;
                Text.WordWrap = oldWordWrap;
                GUI.color = oldColor;
            }
        }
    }
}
