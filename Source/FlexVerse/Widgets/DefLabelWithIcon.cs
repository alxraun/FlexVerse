using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class DefLabelWithIcon : Widget
    {
        [Prop]
        public Behavior<Def> Def { get; set; }

        public DefLabelWithIcon()
        {
            Height = GenUI.SmallIconSize.Point();
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                string label = Def.Value?.LabelCap ?? string.Empty;
                GameFont oldFont = Text.Font;
                bool oldWordWrap = Text.WordWrap;
                try
                {
                    Text.Font = GameFont.Small;
                    Text.WordWrap = false;
                    float rowHeight = GenUI.SmallIconSize;
                    float iconWidth = rowHeight - 2f;
                    float textWidth = string.IsNullOrEmpty(label) ? 0f : Text.CalcSize(label).x;

                    return new Size(
                        NativeControl.Constrain(
                            iconWidth + 6f + textWidth,
                            availableWidth,
                            widthMode
                        ),
                        NativeControl.Constrain(rowHeight, availableHeight, heightMode)
                    );
                }
                finally
                {
                    Text.Font = oldFont;
                    Text.WordWrap = oldWordWrap;
                }
            };

        public override void OnGUI(Rect calculatedRect)
        {
            Def def = Def.Value;
            if (def == null)
                return;

            GameFont oldFont = Text.Font;
            TextAnchor oldAnchor = Text.Anchor;
            bool oldWordWrap = Text.WordWrap;
            Color oldColor = GUI.color;
            try
            {
                Text.Font = GameFont.Small;
                Widgets.DefLabelWithIcon(calculatedRect, def);
            }
            finally
            {
                Text.Font = oldFont;
                Text.Anchor = oldAnchor;
                Text.WordWrap = oldWordWrap;
                GUI.color = oldColor;
            }
        }
    }
}
