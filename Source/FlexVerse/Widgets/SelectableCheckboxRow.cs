using System;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class SelectableCheckboxRow : Widget
    {
        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<bool> Selected { get; set; }

        [Prop]
        public Behavior<bool> Checked { get; set; }

        [Prop]
        public Behavior<Action<bool>> OnValueChange { get; set; }

        [Prop]
        public Behavior<Action<bool>> OnSelectedChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public SelectableCheckboxRow()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
                NativeControl.MeasureRow(Label.Value, width, widthMode, height, heightMode);

        internal void ProposeSelected(bool proposed)
        {
            if (!Disabled.Value && proposed != Selected.Value)
                OnSelectedChange.Value?.Invoke(proposed);
        }

        internal void ProposeChecked(bool proposed)
        {
            if (!Disabled.Value && proposed != Checked.Value)
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            bool selected = Selected.Value;
            bool checkOn = Checked.Value;
            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;
            try
            {
                if (Disabled.Value)
                {
                    GUI.enabled = false;
                    GUI.color = oldColor * Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);
                }

                Widgets.CheckboxLabeledSelectable(
                    calculatedRect,
                    Label.Value ?? "",
                    ref selected,
                    ref checkOn
                );
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }

            ProposeSelected(selected);
            ProposeChecked(checkOn);
        }
    }
}
