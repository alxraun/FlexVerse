// parents: @.frostline/graph/s-xunit.xml

using System;
using UnityEngine;

namespace Verse.Sound
{
    public static class MouseoverSounds
    {
        public static void DoRegion(Rect rect) { }
    }
}

namespace Verse
{
    public struct FloatRange
    {
        public float min;
        public float max;

        public FloatRange(float min, float max)
        {
            this.min = min;
            this.max = max;
        }
    }

    public enum GameFont : byte
    {
        Tiny,
        Small,
        Medium,
    }

    public static class Text
    {
        public static GUIStyle CurTextFieldStyle { get; } = new GUIStyle();
        public static GUIStyle CurTextAreaStyle { get; } = new GUIStyle();
        public static GUIStyle CurTextAreaReadOnlyStyle { get; } = new GUIStyle();
        public static GUIStyle CurFontStyle { get; } = new GUIStyle();
        public static GameFont Font { get; set; } = GameFont.Small;
        public static TextAnchor Anchor { get; set; }
        public static bool WordWrap { get; set; }

        public static Vector2 CalcSize(string text) => new Vector2((text?.Length ?? 0) * 7f, 20f);

        public static float CalcHeight(string text, float width) => CalcSize(text).y;

        public static string ClampTextWithEllipsis(Rect rect, string text) => text;
    }

    public struct TipSignal
    {
        public static implicit operator TipSignal(string text) => default;
    }

    public static class TooltipHandler
    {
        public static void TipRegion(Rect rect, TipSignal tip) { }
    }

    public static class Widgets
    {
        public static bool ButtonInvisible(Rect butRect, bool doMouseoverSound = true) => false;

        public static int ButtonTextCalls;
        public static Matrix4x4 LastButtonMatrix;
        public static Rect LastButtonRect;

        public static bool ButtonText(
            Rect rect,
            string label,
            bool drawBackground = true,
            bool doMouseoverSound = true,
            bool active = true,
            TextAnchor? overrideTextAnchor = null
        )
        {
            ButtonTextCalls++;
            LastButtonMatrix = GUI.matrix;
            LastButtonRect = rect;
            return false;
        }

        public static void Label(Rect rect, string label) { }

        public static void DrawBox(Rect rect, int thickness = 1, Texture2D lineTexture = null) { }

        public static void Checkbox(
            float x,
            float y,
            ref bool checkOn,
            float size = 24f,
            bool disabled = false,
            bool paintable = false,
            Texture2D texChecked = null,
            Texture2D texUnchecked = null
        ) { }

        public static float HorizontalSlider(
            Rect rect,
            float value,
            float min,
            float max,
            bool middleAlignment = false,
            string label = null,
            string leftAlignedLabel = null,
            string rightAlignedLabel = null,
            float roundTo = -1f
        ) => value;

        public static void ScrollHorizontal(
            Rect outRect,
            ref Vector2 scrollPosition,
            Rect viewRect,
            float ScrollWheelSpeed = 20f
        ) { }

        public static void BeginScrollView(
            Rect outRect,
            ref Vector2 scrollPosition,
            Rect viewRect,
            bool showScrollbars = true
        ) { }

        public static void EndScrollView() { }

        public static void DrawBoxSolid(Rect rect, Color color) { }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class StaticConstructorOnStartupAttribute : Attribute { }

    public static class Log
    {
        public static void Error(string msg) { }

        public static void ErrorOnce(string msg, int id) { }

        public static void Warning(string msg) { }

        public static void WarningOnce(string msg, int id) { }

        public static void Message(string msg) { }
    }
}
