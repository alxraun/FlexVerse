using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public readonly struct DropdownOption<T>
    {
        public string Label { get; }

        public T Value { get; }

        public bool Disabled { get; }

        public Texture2D Icon { get; }

        public DropdownOption(string label, T value, bool disabled = false, Texture2D icon = null)
        {
            Label = label;
            Value = value;
            Disabled = disabled;
            Icon = icon;
        }
    }

    public partial class Dropdown<T> : Widget
    {
        [Prop]
        public Behavior<T> Value { get; set; }

        [Prop]
        public Behavior<IReadOnlyList<DropdownOption<T>>> Options { get; set; } =
            Array.Empty<DropdownOption<T>>();

        [Prop]
        public Behavior<Action<T>> OnValueChange { get; set; }

        [Prop]
        public Behavior<string> Label { get; set; }

        [Prop]
        public Behavior<Texture2D> Icon { get; set; }

        [Prop]
        public Behavior<Color> IconColor { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<Action> OnOpen { get; set; }

        [Prop]
        public Behavior<bool> Paintable { get; set; } = false;

        public Dropdown()
        {
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                var icon = Icon.Value;
                float intrinsicWidth;
                float intrinsicHeight = 30f;

                if (icon != null)
                {
                    intrinsicWidth = Mathf.Max(intrinsicHeight, icon.width);
                    intrinsicHeight = Mathf.Max(intrinsicHeight, icon.height);
                }
                else
                {
                    GameFont fontBefore = Text.Font;
                    try
                    {
                        Text.Font = GameFont.Small;
                        Vector2 textSize = Text.CalcSize(ResolveLabel());
                        intrinsicWidth = Mathf.Max(80f, textSize.x + 16f);
                    }
                    finally
                    {
                        Text.Font = fontBefore;
                    }
                }

                float measuredWidth = widthMode switch
                {
                    MeasureMode.Exactly => width,
                    MeasureMode.AtMost => Mathf.Min(intrinsicWidth, width),
                    _ => intrinsicWidth,
                };
                float measuredHeight = heightMode switch
                {
                    MeasureMode.Exactly => height,
                    MeasureMode.AtMost => Mathf.Min(intrinsicHeight, height),
                    _ => intrinsicHeight,
                };

                return new Size(Mathf.Max(0f, measuredWidth), Mathf.Max(0f, measuredHeight));
            };

        internal void ProposeValue(T proposed)
        {
            if (!Disabled.Value && !EqualityComparer<T>.Default.Equals(proposed, Value.Value))
                OnValueChange.Value?.Invoke(proposed);
        }

        public override void OnMouseUp(FlexEvent e)
        {
            e.StopPropagation();
        }

        public override void OnGUI(Rect calculatedRect)
        {
            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);

            var oldColor = GUI.color;
            var oldEnabled = GUI.enabled;
            try
            {
                GUI.enabled = oldEnabled && !Disabled.Value;
                if (Disabled.Value)
                {
                    var icon = Icon.Value;
                    if (icon != null)
                    {
                        GUI.color = oldColor * IconColor.Value * new Color(0.5f, 0.5f, 0.5f, 1f);
                        Widgets.DrawTextureFitted(calculatedRect, icon, 1f);
                    }
                    else
                    {
                        Widgets.ButtonText(calculatedRect, ResolveLabel(), true, false, false);
                    }
                    GenUI.AbsorbClicksInRect(calculatedRect);
                    return;
                }

                Widgets.Dropdown(
                    calculatedRect,
                    Value.Value,
                    IconColor.Value,
                    target => target,
                    target => BuildMenu(),
                    ResolveLabel(),
                    Icon.Value,
                    null,
                    null,
                    OnOpen.Value,
                    Paintable.Value
                );
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }
        }

        private string ResolveLabel()
        {
            string explicitLabel = Label.Value;
            if (!string.IsNullOrEmpty(explicitLabel))
                return explicitLabel;

            T current = Value.Value;
            var options = Options.Value;
            if (options != null)
            {
                for (int i = 0; i < options.Count; i++)
                {
                    var option = options[i];
                    if (EqualityComparer<T>.Default.Equals(option.Value, current))
                        return option.Label ?? "";
                }
            }

            return current is null ? "" : current.ToString();
        }

        private IEnumerable<Widgets.DropdownMenuElement<T>> BuildMenu()
        {
            var options = Options.Value;
            if (options == null)
                yield break;

            for (int i = 0; i < options.Count; i++)
            {
                var option = options[i];
                Action action = null;
                if (!option.Disabled)
                    action = () => ProposeValue(option.Value);

                FloatMenuOption menuOption =
                    option.Icon != null
                        ? new FloatMenuOption(
                            option.Label ?? "",
                            action,
                            option.Icon,
                            UnityEngine.Color.white
                        )
                        : new FloatMenuOption(option.Label ?? "", action);

                yield return new Widgets.DropdownMenuElement<T>
                {
                    option = menuOption,
                    payload = option.Value,
                };
            }
        }
    }
}
