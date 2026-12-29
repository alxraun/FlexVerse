using System;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class InfoCardButton : Widget
    {
        [Prop]
        public Behavior<Def> Def { get; set; }

        [Prop]
        public Behavior<Thing> Thing { get; set; }

        [Prop]
        public Behavior<ThingDef> StuffDef { get; set; }

        [Prop]
        public Behavior<Hediff> Hediff { get; set; }

        [Prop]
        public Behavior<Faction> Faction { get; set; }

        [Prop]
        public Behavior<WorldObject> WorldObject { get; set; }

        [Prop]
        public Behavior<Action> OnClick { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public InfoCardButton()
        {
            Width = Widgets.InfoCardButtonSize.Point();
            Height = Widgets.InfoCardButtonSize.Point();
            FlexShrink = 0f;
        }

        public override void OnGUI(Rect calculatedRect)
        {
            bool oldEnabled = GUI.enabled;
            Color oldColor = GUI.color;
            try
            {
                if (Disabled.Value)
                {
                    GUI.enabled = false;
                    GUI.color = oldColor * UnityEngine.Color.gray;
                }

                bool opened;
                if (Thing.Value != null)
                    opened = Widgets.InfoCardButtonCentered(calculatedRect, Thing.Value);
                else if (Def.Value is ThingDef def && StuffDef.Value != null)
                    opened = Widgets.InfoCardButton(
                        calculatedRect.x,
                        calculatedRect.y,
                        def,
                        StuffDef.Value
                    );
                else if (Def.Value != null)
                    opened = Widgets.InfoCardButton(calculatedRect, Def.Value);
                else if (Hediff.Value != null)
                    opened = Widgets.InfoCardButton(calculatedRect, Hediff.Value);
                else if (Faction.Value != null)
                    opened = Widgets.InfoCardButtonCentered(calculatedRect, Faction.Value);
                else if (WorldObject.Value != null)
                    opened = Widgets.InfoCardButton(
                        calculatedRect.x,
                        calculatedRect.y,
                        WorldObject.Value
                    );
                else
                    return;

                if (opened && !Disabled.Value)
                    OnClick.Value?.Invoke();

                if (!string.IsNullOrEmpty(Tooltip.Value))
                    TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
            finally
            {
                GUI.enabled = oldEnabled;
                GUI.color = oldColor;
            }
        }
    }
}
