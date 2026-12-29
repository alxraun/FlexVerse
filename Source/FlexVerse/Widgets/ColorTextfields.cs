using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ColorTextfields : Widget
    {
        private const float ComponentRowHeight = 30f;
        private const float ComponentRowMargin = 4f;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<Action<Color>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<Verse.Widgets.ColorComponents> Editable { get; set; } =
            Verse.Widgets.ColorComponents.All;

        [Prop]
        public Behavior<Verse.Widgets.ColorComponents> Visible { get; set; } =
            Verse.Widgets.ColorComponents.All;

        private string[] _buffers = new string[6];
        private Color _colorBuffer;
        private string _previousFocusedControlName;

        public ColorTextfields()
        {
            FlexShrink = 0f;
        }

        private static int CountVisible(Verse.Widgets.ColorComponents components)
        {
            int count = 0;
            for (int i = 0; i < 6; i++)
            {
                if ((components & (Verse.Widgets.ColorComponents)(1 << i)) != 0)
                    count++;
            }
            return count;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                float preferredWidth =
                    Width.Value.unit == Unit.Point && Width.Value.value >= 0f
                        ? Width.Value.value
                        : 125f;
                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => Mathf.Max(0f, availableWidth),
                    MeasureMode.AtMost => Mathf.Min(preferredWidth, Mathf.Max(0f, availableWidth)),
                    _ => preferredWidth,
                };

                int rows = CountVisible(Visible.Value);
                float preferredHeight = rows * (ComponentRowHeight + ComponentRowMargin);
                if (Height.Value.unit == Unit.Point && Height.Value.value >= 0f)
                    preferredHeight = Height.Value.value;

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

            var visible = Visible.Value;
            if (visible == Verse.Widgets.ColorComponents.None)
                return;

            Color current = Color.Value;
            string controlName = Engine.FocusManager.Register(this) + ":";
            var aggregator = new RectAggregator(
                new Rect(calculatedRect.position, new Vector2(calculatedRect.width, 0f)),
                GetHashCode()
            );

            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;
            try
            {
                bool disabled = Disabled.Value;
                if (disabled)
                {
                    GUI.enabled = false;
                    GUI.color = oldColor * UnityEngine.Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);

                    string focused = GUI.GetNameOfFocusedControl();
                    if (
                        !string.IsNullOrEmpty(focused)
                        && focused.StartsWith(controlName, StringComparison.Ordinal)
                    )
                        GUI.FocusControl(null);
                }

                bool changed = Widgets.ColorTextfields(
                    ref aggregator,
                    ref current,
                    ref _buffers,
                    ref _colorBuffer,
                    _previousFocusedControlName,
                    controlName,
                    Editable.Value & visible,
                    visible
                );

                if (Event.current != null && Event.current.type == EventType.Layout)
                    _previousFocusedControlName = GUI.GetNameOfFocusedControl();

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
