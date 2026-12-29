using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class DefIcon : Widget
    {
        [Prop]
        public Behavior<Def> Def { get; set; }

        [Prop]
        public Behavior<ThingDef> StuffDef { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        public DefIcon()
        {
            Width = GenUI.SmallIconSize.Point();
            Height = GenUI.SmallIconSize.Point();
            FlexShrink = 0f;
        }

        public override void OnGUI(Rect calculatedRect)
        {
            Color oldColor = GUI.color;
            try
            {
                if (Def.Value != null)
                {
                    Widgets.DefIcon(calculatedRect, Def.Value, StuffDef.Value);
                }

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                GUI.color = oldColor;
            }
        }
    }
}
