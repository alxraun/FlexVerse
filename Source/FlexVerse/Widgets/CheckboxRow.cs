using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class CheckboxRow : Widget
    {
        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<bool> Checked { get; set; }

        [Prop]
        public Behavior<Action<bool>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<bool> Paintable { get; set; } = false;

        public CheckboxRow()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
                NativeControl.MeasureRow(Label.Value, width, widthMode, height, heightMode);

        internal void ProposeChecked(bool proposed)
        {
            if (!Disabled.Value && proposed != Checked.Value)
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!Disabled.Value)
                Widgets.DrawHighlightIfMouseover(calculatedRect);

            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            bool currentState = Checked.Value;
            Widgets.CheckboxLabeled(
                calculatedRect,
                Label.Value ?? "",
                ref currentState,
                Disabled.Value,
                paintable: Paintable.Value
            );
            ProposeChecked(currentState);
        }
    }
}
