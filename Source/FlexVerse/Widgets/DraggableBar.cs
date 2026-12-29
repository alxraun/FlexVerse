using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class DraggableBar : Widget
    {
        private const float DefaultHeight = 22f;
        private const float TargetOverhang = 3f;

        private static Texture2D _fillTexture;
        private static Texture2D _highlightTexture;
        private static Texture2D _emptyTexture;
        private static Texture2D _targetTexture;

        private bool _draggingBar;

        [Prop]
        public Behavior<float> Value { get; set; } = 0f;

        [Prop]
        public Behavior<float> TargetValue { get; set; } = 0f;

        [Prop]
        public Behavior<float> MinValue { get; set; } = 0f;

        [Prop]
        public Behavior<float> MaxValue { get; set; } = 1f;

        [Prop]
        public Behavior<int> Increments { get; set; } = 20;

        [Prop]
        public Behavior<IEnumerable<float>> BandPercentages { get; set; }

        [Prop]
        public Behavior<Action<float>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public DraggableBar()
        {
            Width = 100.Percent();
            FlexShrink = 1;
        }

        private static Texture2D FillTexture =>
            _fillTexture ??= SolidColorMaterials.NewSolidColorTexture(
                new Color(0.34f, 0.42f, 0.43f)
            );

        private static Texture2D HighlightTexture =>
            _highlightTexture ??= SolidColorMaterials.NewSolidColorTexture(
                new Color(0.43f, 0.54f, 0.55f)
            );

        private static Texture2D EmptyTexture =>
            _emptyTexture ??= SolidColorMaterials.NewSolidColorTexture(
                new Color(0.03f, 0.035f, 0.05f)
            );

        private static Texture2D TargetTexture =>
            _targetTexture ??= SolidColorMaterials.NewSolidColorTexture(
                new Color(0.74f, 0.97f, 0.8f)
            );

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
                new Size(
                    NativeControl.Constrain(80f, width, widthMode),
                    NativeControl.Constrain(DefaultHeight, height, heightMode)
                );

        internal void ProposeTarget(float proposed)
        {
            if (!Disabled.Value && !Mathf.Approximately(proposed, TargetValue.Value))
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            var oldEnabled = GUI.enabled;
            var oldColor = GUI.color;

            try
            {
                if (Disabled.Value)
                {
                    _draggingBar = false;
                    GUI.enabled = false;
                    GUI.color = oldColor * Color.gray;
                    GenUI.AbsorbClicksInRect(calculatedRect);
                }

                Rect barRect = calculatedRect;
                if (barRect.height > TargetOverhang * 2f)
                {
                    barRect.yMin += TargetOverhang;
                    barRect.yMax -= TargetOverhang;
                }

                bool dragging = _draggingBar && !Disabled.Value;
                float target = TargetValue.Value;
                Widgets.DraggableBar(
                    barRect,
                    FillTexture,
                    HighlightTexture,
                    EmptyTexture,
                    TargetTexture,
                    ref dragging,
                    Value.Value,
                    ref target,
                    BandPercentages.Value,
                    Mathf.Max(1, Increments.Value),
                    MinValue.Value,
                    MaxValue.Value
                );

                if (Disabled.Value)
                {
                    _draggingBar = false;
                }
                else
                {
                    _draggingBar = dragging;
                    ProposeTarget(target);
                }
            }
            finally
            {
                if (Disabled.Value)
                    _draggingBar = false;
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }
        }

        public override void OnUnmount()
        {
            _draggingBar = false;
        }
    }
}
