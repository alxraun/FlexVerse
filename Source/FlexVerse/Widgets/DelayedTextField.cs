// parents: @.frostline/graph/m-text-field-widget.xml

using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class DelayedTextField : Widget
    {
        [Prop]
        public Behavior<string> Value { get; set; } = "";

        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<Action<string>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        private string _buffer;
        private string _lastExternalValue;
        private string _previousFocusedControlName;

        public DelayedTextField()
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

        public override void OnMouseDown(FlexEvent e)
        {
            if (Disabled.Value)
                return;

            Engine.FocusManager.RequestFocus(this);
            e.StopPropagation();
        }

        internal void ProposeValue(string proposed)
        {
            string current = Value.Value ?? "";
            proposed ??= "";
            if (!Disabled.Value && proposed != current)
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
            string current = Value.Value ?? "";

            if (_buffer == null || current != _lastExternalValue || disabled)
                _buffer = current;

            string controlName = Engine.FocusManager.Register(this);
            if (disabled && Engine.FocusManager.HasFocus(this))
                GUI.FocusControl(null);

            bool oldEnabled = GUI.enabled;
            try
            {
                GUI.enabled = oldEnabled && !disabled;
                string proposed = Widgets.DelayedTextField(
                    rect,
                    current,
                    ref _buffer,
                    _previousFocusedControlName,
                    controlName
                );
                if (disabled)
                    _buffer = current;
                ProposeValue(proposed);
            }
            finally
            {
                GUI.enabled = oldEnabled;
            }

            _previousFocusedControlName = GUI.GetNameOfFocusedControl();
            _lastExternalValue = current;
        }
    }
}
