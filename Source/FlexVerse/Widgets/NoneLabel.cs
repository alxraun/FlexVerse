using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class NoneLabel : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; }

        public NoneLabel()
        {
            Height = 25f.Point();
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                string content = Content.Value ?? (string)"NoneBrackets".Translate();
                GameFont oldFont = Text.Font;
                bool oldWordWrap = Text.WordWrap;
                try
                {
                    Text.Font = GameFont.Small;
                    Text.WordWrap = false;
                    float width = Text.CalcSize(content).x;
                    return new Size(
                        NativeControl.Constrain(width, availableWidth, widthMode),
                        NativeControl.Constrain(25f, availableHeight, heightMode)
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
            GameFont oldFont = Text.Font;
            TextAnchor oldAnchor = Text.Anchor;
            bool oldWordWrap = Text.WordWrap;
            Color oldColor = GUI.color;
            try
            {
                Text.Font = GameFont.Small;
                GUI.BeginGroup(calculatedRect);
                try
                {
                    float curY = 0f;
                    Widgets.NoneLabel(ref curY, calculatedRect.width, Content.Value);
                }
                finally
                {
                    GUI.EndGroup();
                }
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
