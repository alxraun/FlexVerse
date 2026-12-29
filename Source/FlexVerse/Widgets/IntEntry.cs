// parents: @.frostline/graph/m-text-field-widget.xml

using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class IntEntry : Widget
    {
        [Prop]
        public Behavior<int> Value { get; set; } = 0;

        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<int> Multiplier { get; set; } = 1;

        [Prop]
        public Behavior<Action<int>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        private string _buffer;
        private int _lastExternalValue;
        private bool _hasExternalValue;

        public IntEntry()
        {
            FlexShrink = 0f;
        }

        private bool HasLabel => !string.IsNullOrEmpty(Label.Value);

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
                FieldWidgets.Measure(
                    HasLabel ? 300f : 200f,
                    FieldWidgets.SingleLineHeight,
                    availableWidth,
                    widthMode,
                    availableHeight,
                    heightMode
                );

        internal void ProposeValue(int proposed)
        {
            if (!Disabled.Value && proposed != Value.Value)
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            DrawField(
                HasLabel
                    ? FieldWidgets.DrawLabelAndGetFieldRect(calculatedRect, Label.Value)
                    : calculatedRect
            );
        }

        protected virtual void DrawField(Rect rect)
        {
            bool disabled = Disabled.Value;
            Rect fieldRect = GetTextFieldRect(rect);
            if (disabled)
                FieldWidgets.ClearNativeTextFieldFocus(fieldRect);

            int current = Value.Value;
            bool focused =
                GUI.GetNameOfFocusedControl() == FieldWidgets.NativeTextFieldControlName(fieldRect);
            if (!_hasExternalValue || current != _lastExternalValue || !focused)
                _buffer = current.ToString();

            bool oldEnabled = GUI.enabled;
            try
            {
                GUI.enabled = oldEnabled && !disabled;
                int proposed = current;
                Widgets.IntEntry(rect, ref proposed, ref _buffer, Multiplier.Value);
                ProposeValue(proposed);
            }
            finally
            {
                GUI.enabled = oldEnabled;
            }

            _lastExternalValue = current;
            _hasExternalValue = true;
        }

        private static Rect GetTextFieldRect(Rect rect)
        {
            int buttonWidth = Mathf.Min(FieldWidgets.IntEntryButtonWidth, (int)rect.width / 5);
            return new Rect(
                rect.xMin + buttonWidth * 2f,
                rect.yMin,
                rect.width - buttonWidth * 4f,
                rect.height
            );
        }
    }
}
