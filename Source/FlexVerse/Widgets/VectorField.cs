// parents: @.frostline/graph/m-text-field-widget.xml

using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class VectorField : Widget
    {
        [Prop]
        public Behavior<Vector3> Value { get; set; } = Vector3.zero;

        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<float> MinValue { get; set; } = 0f;

        [Prop]
        public Behavior<float> MaxValue { get; set; } = 1E+09f;

        [Prop]
        public Behavior<Action<Vector3>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        private string[] _buffer = new string[3];
        private Vector3 _lastExternalValue;
        private bool _hasExternalValue;

        public VectorField()
        {
            FlexShrink = 0f;
        }

        private bool HasLabel => !string.IsNullOrEmpty(Label.Value);

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
                FieldWidgets.Measure(
                    HasLabel ? 320f : 180f,
                    FieldWidgets.SingleLineHeight,
                    availableWidth,
                    widthMode,
                    availableHeight,
                    heightMode
                );

        internal void ProposeValue(Vector3 proposed)
        {
            if (Disabled.Value)
                return;

            Vector3 current = Value.Value;
            if (
                !Mathf.Approximately(proposed.x, current.x)
                || !Mathf.Approximately(proposed.y, current.y)
                || !Mathf.Approximately(proposed.z, current.z)
            )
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
            GetComponentRects(rect, out var xRect, out var yRect, out var zRect);

            bool disabled = Disabled.Value;
            if (disabled)
            {
                FieldWidgets.ClearNativeTextFieldFocus(xRect);
                FieldWidgets.ClearNativeTextFieldFocus(yRect);
                FieldWidgets.ClearNativeTextFieldFocus(zRect);
            }

            Vector3 current = Value.Value;
            string focusedName = GUI.GetNameOfFocusedControl();
            bool focused =
                focusedName == FieldWidgets.NativeTextFieldControlName(xRect)
                || focusedName == FieldWidgets.NativeTextFieldControlName(yRect)
                || focusedName == FieldWidgets.NativeTextFieldControlName(zRect);
            bool externalChanged =
                !_hasExternalValue
                || current.x != _lastExternalValue.x
                || current.y != _lastExternalValue.y
                || current.z != _lastExternalValue.z;

            if (externalChanged || !focused)
            {
                _buffer[0] = FieldWidgets.FormatFloat(current.x);
                _buffer[1] = FieldWidgets.FormatFloat(current.y);
                _buffer[2] = FieldWidgets.FormatFloat(current.z);
            }

            bool oldEnabled = GUI.enabled;
            try
            {
                GUI.enabled = oldEnabled && !disabled;
                Vector3 proposed = current;
                Widgets.TextFieldVector(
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

        private static void GetComponentRects(
            Rect rect,
            out Rect xRect,
            out Rect yRect,
            out Rect zRect
        )
        {
            float width = rect.width / 3f - 4f;
            xRect = new Rect(rect.x, rect.y, width, rect.height);
            yRect = new Rect(xRect.xMax + 4f, rect.y, width, rect.height);
            zRect = new Rect(yRect.xMax + 4f, rect.y, width, rect.height);
        }
    }
}
