using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class ThingIcon : Widget
    {
        [Prop]
        public Behavior<Thing> Thing { get; set; }

        [Prop]
        public Behavior<ThingDef> ThingDef { get; set; }

        [Prop]
        public Behavior<ThingDef> StuffDef { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        public ThingIcon()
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
                if (Thing.Value is Thing thing)
                {
                    Widgets.ThingIcon(calculatedRect, thing);
                }
                else if (ThingDef.Value is ThingDef def)
                {
                    Widgets.ThingIcon(calculatedRect, def, StuffDef.Value);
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
