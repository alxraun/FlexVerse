// parents: @.frostline/graph/m-text-field-widget.xml

using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class NumericField : Widget
    {
        [Prop]
        public Behavior<float> Value { get; set; } = 0f;

        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<float> MinValue { get; set; } = 0f;

        [Prop]
        public Behavior<float> MaxValue { get; set; } = 1E+09f;

        [Prop]
        public Behavior<Action<float>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        private string _buffer;
        private float _lastExternalValue;
        private bool _hasExternalValue;

        public NumericField()
        {
            FlexShrink = 0f;
        }

        private bool HasLabel => !string.IsNullOrEmpty(Label.Value);

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
                FieldWidgets.Measure(
                    HasLabel ? FieldWidgets.LabeledSingleLineWidth : FieldWidgets.SingleLineWidth,
                    FieldWidgets.SingleLineHeight,
                    availableWidth,
                    widthMode,
                    availableHeight,
                    heightMode
                );

        internal void ProposeValue(float proposed)
        {
            if (!Disabled.Value && !Mathf.Approximately(proposed, Value.Value))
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
            if (disabled)
                FieldWidgets.ClearNativeTextFieldFocus(rect);

            float current = Value.Value;
            bool focused =
                GUI.GetNameOfFocusedControl() == FieldWidgets.NativeTextFieldControlName(rect);
            if (!_hasExternalValue || current != _lastExternalValue || !focused)
                _buffer = FieldWidgets.FormatFloat(current);

            bool oldEnabled = GUI.enabled;
            try
            {
                GUI.enabled = oldEnabled && !disabled;
                float proposed = current;
                Widgets.TextFieldNumeric(
                    rect,
                    ref proposed,
                    ref _buffer,
                    MinValue.Value,
                    MaxValue.Value
                );
                ProposeValue(proposed);
            }
            finally
            {
                GUI.enabled = oldEnabled;
            }

            _lastExternalValue = current;
            _hasExternalValue = true;
        }
    }
}
