using System.Threading;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    internal static class NativeControl
    {
        // All three Verse range controls share one draggingId. Zero means idle.
        private static int nextRangeId;

        public static int NewRangeId() => Interlocked.Decrement(ref nextRangeId);

        public static float Constrain(float natural, float available, MeasureMode mode) =>
            mode switch
            {
                MeasureMode.Exactly => Mathf.Max(0, available),
                MeasureMode.AtMost => Mathf.Clamp(natural, 0, Mathf.Max(0, available)),
                _ => Mathf.Max(0, natural),
            };

        public static Size MeasureRow(
            string label,
            float width,
            MeasureMode widthMode,
            float height,
            MeasureMode heightMode
        )
        {
            var font = Text.Font;
            var wrap = Text.WordWrap;
            try
            {
                Text.Font = GameFont.Small;
                Text.WordWrap = false;
                var size = string.IsNullOrEmpty(label) ? Vector2.zero : Text.CalcSize(label);
                return new Size(
                    Constrain(size.x + Widgets.CheckboxSize, width, widthMode),
                    Constrain(Mathf.Max(size.y, Widgets.CheckboxSize), height, heightMode)
                );
            }
            finally
            {
                Text.Font = font;
                Text.WordWrap = wrap;
            }
        }
    }
}
