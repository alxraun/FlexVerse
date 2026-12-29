// parents: @.frostline/graph/m-text-field-widget.xml

using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class TextArea : Widget
    {
        [Prop]
        public Behavior<string> Value { get; set; } = "";

        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<bool> ReadOnly { get; set; } = false;

        [Prop]
        public Behavior<Action<string>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public TextArea()
        {
            FlexShrink = 0f;
        }

        private bool HasLabel => !string.IsNullOrEmpty(Label.Value);

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
                FieldWidgets.Measure(
                    HasLabel ? 240f : FieldWidgets.SingleLineWidth,
                    FieldWidgets.TextAreaHeight,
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
            if (!Disabled.Value && !ReadOnly.Value && proposed != current)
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
            string controlName = Engine.FocusManager.Register(this);
            if (disabled && Engine.FocusManager.HasFocus(this))
                GUI.FocusControl(null);

            bool oldEnabled = GUI.enabled;
            try
            {
                GUI.enabled = oldEnabled && !disabled;
                GUI.SetNextControlName(controlName);
                string current = Value.Value ?? "";
                string proposed = Widgets.TextArea(rect, current, ReadOnly.Value) ?? "";
                ProposeValue(proposed);
            }
            finally
            {
                GUI.enabled = oldEnabled;
            }
        }
    }
}
