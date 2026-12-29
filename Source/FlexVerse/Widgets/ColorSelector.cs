using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ColorSelector : Widget
    {
        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<IReadOnlyList<Color>> Colors { get; set; }

        [Prop]
        public Behavior<Texture> Icon { get; set; }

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

        public ColorSelector()
        {
            FlexShrink = 0f;
        }

        private static int GetColumnCount(
            float width,
            int count,
            int colorSize,
            int colorPadding,
            bool hasIcon
        )
        {
            if (count <= 0)
                return 1;
            float iconWidth = hasIcon ? colorSize * 4f + 10f : 0f;
            float boxSize = colorSize + colorPadding * 2f;
            float cellSize = Mathf.Max(1f, boxSize + colorPadding);
            return Mathf.Max(1, Mathf.FloorToInt((width - iconWidth + colorPadding) / cellSize));
        }

        private float PreferredHeight(float width, int count)
        {
            int colorSize = Mathf.Max(0, ColorSize.Value);
            int colorPadding = Mathf.Max(0, ColorPadding.Value);
            bool hasIcon = Icon.Value != null;
            float boxSize = colorSize + colorPadding * 2f;
            int columns = GetColumnCount(width, count, colorSize, colorPadding, hasIcon);
            int rows = Mathf.CeilToInt((float)count / columns);
            float gridHeight = rows > 0 ? rows * boxSize + (rows - 1) * colorPadding : 0f;
            float iconHeight = hasIcon ? colorSize * 4f + 10f : 0f;
            return Mathf.Max(gridHeight, iconHeight);
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                float preferredWidth =
                    Width.Value.unit == Unit.Point && Width.Value.value >= 0f
                        ? Width.Value.value
                        : 250f;

                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableWidth),
                    MeasureMode.AtMost => Mathf.Min(preferredWidth, Mathf.Max(0f, availableWidth)),
                    _ => preferredWidth,
                };

                int count = Colors.Value?.Count ?? 0;
                float preferredHeight =
                    Height.Value.unit == Unit.Point && Height.Value.value >= 0f
                        ? Height.Value.value
                        : PreferredHeight(measuredWidth, count);

                float measuredHeight = heightMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableHeight),
                    MeasureMode.AtMost => Mathf.Min(
                        preferredHeight,
                        Mathf.Max(0f, availableHeight)
                    ),
                    _ => preferredHeight,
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

            IReadOnlyList<Color> colors = Colors.Value ?? Array.Empty<Color>();
            int count = colors.Count;
            Texture icon = Icon.Value;
            int colorSize = Mathf.Max(0, ColorSize.Value);
            int colorPadding = Mathf.Max(0, ColorPadding.Value);
            float boxSize = colorSize + colorPadding * 2f;
            float iconArea = icon != null ? colorSize * 4f + 10f : 0f;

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
                int columns = GetColumnCount(
                    calculatedRect.width,
                    count,
                    colorSize,
                    colorPadding,
                    icon != null
                );
                int rows = Mathf.CeilToInt((float)count / columns);
                float yOffset =
                    icon != null
                        ? Mathf.Max(0f, (iconArea - boxSize * rows - colorPadding) / 2f)
                        : 0f;

                bool changed = false;
                Widgets.BeginGroup(calculatedRect);
                try
                {
                    Widgets.ColorSelectorIcon(
                        new Rect(5f, 5f, colorSize * 4f, colorSize * 4f),
                        icon,
                        current
                    );

                    for (int i = 0; i < count; i++)
                    {
                        int row = i / columns;
                        int column = i % columns;
                        var boxRect = new Rect(
                            iconArea + column * boxSize + column * colorPadding,
                            yOffset + row * boxSize + row * colorPadding,
                            boxSize,
                            boxSize
                        );
                        if (
                            Widgets.ColorBox(
                                boxRect,
                                ref current,
                                colors[i],
                                colorSize,
                                colorPadding
                            )
                        )
                            changed = true;
                    }
                }
                finally
                {
                    Widgets.EndGroup();
                }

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
