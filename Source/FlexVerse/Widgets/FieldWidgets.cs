// parents: @.frostline/graph/m-text-field-widget.xml

using UnityEngine;
using Verse;

namespace FlexVerse
{
    internal static class FieldWidgets
    {
        public const float SingleLineWidth = 100f;
        public const float SingleLineHeight = 30f;
        public const float TextAreaHeight = 90f;
        public const float LabeledSingleLineWidth = 200f;
        public const int IntEntryButtonWidth = 40;

        public static Size Measure(
            float intrinsicWidth,
            float intrinsicHeight,
            float availableWidth,
            MeasureMode widthMode,
            float availableHeight,
            MeasureMode heightMode
        )
        {
            float measuredWidth = widthMode switch
            {
                MeasureMode.Exactly => availableWidth,
                MeasureMode.AtMost => Mathf.Min(intrinsicWidth, availableWidth),
                _ => intrinsicWidth,
            };

            float measuredHeight = heightMode switch
            {
                MeasureMode.Exactly => availableHeight,
                MeasureMode.AtMost => Mathf.Min(intrinsicHeight, availableHeight),
                _ => intrinsicHeight,
            };

            return new Size(Mathf.Max(0f, measuredWidth), Mathf.Max(0f, measuredHeight));
        }

        public static string FormatFloat(float value) => value.ToString("0.##########");

        public static string NativeTextFieldControlName(Rect rect) =>
            "TextField" + rect.y.ToString("F0") + rect.x.ToString("F0");

        public static void ClearNativeTextFieldFocus(Rect rect)
        {
            if (GUI.GetNameOfFocusedControl() == NativeTextFieldControlName(rect))
                GUI.FocusControl(null);
        }

        public static Rect DrawLabelAndGetFieldRect(Rect rect, string label)
        {
            Rect labelRect = rect.LeftHalf().Rounded();
            Rect fieldRect = rect.RightHalf().Rounded();

            TextAnchor anchorBefore = Text.Anchor;
            try
            {
                Text.Anchor = TextAnchor.MiddleRight;
                Widgets.Label(labelRect, label ?? "");
            }
            finally
            {
                Text.Anchor = anchorBefore;
            }

            return fieldRect;
        }
    }
}
