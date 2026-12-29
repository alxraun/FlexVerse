using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class HyperlinkWithIcon : Widget
    {
        [Prop]
        public Behavior<Dialog_InfoCard.Hyperlink> Hyperlink { get; set; }

        [Prop]
        public Behavior<string> Content { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        public HyperlinkWithIcon()
        {
            Height = GenUI.SmallIconSize.Point();
            FlexShrink = 0f;
        }

        protected override MeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
                NativeControl.MeasureRow(ResolveLabel(), width, widthMode, height, heightMode);

        // Hyperlink.Label itself consults the current game's hidden item registry.
        private string ResolveLabel()
        {
            var link = Hyperlink.Value;
            if (Content.Value != null)
                return Content.Value;
            if (Current.Game == null)
                return link.thing?.LabelCap ?? (string)(link.def?.LabelCap ?? string.Empty);
            return link.Label;
        }

        public override void OnGUI(Rect rect)
        {
            var link = Hyperlink.Value;
            if (string.IsNullOrEmpty(ResolveLabel()))
                return;
            var color = GUI.color;
            var enabled = GUI.enabled;
            var anchor = Text.Anchor;
            var wrap = Text.WordWrap;
            try
            {
                GUI.enabled = enabled && !Disabled.Value;
                if (Current.Game != null)
                    Widgets.HyperlinkWithIcon(rect, link, Content.Value, truncateLabel: true);
                else
                {
                    var icon = new Rect(rect.x, rect.y, rect.height, rect.height);
                    if (link.thing != null)
                        Widgets.ThingIcon(icon, link.thing);
                    else if (link.def != null)
                        Widgets.DefIcon(icon, link.def);
                    rect.x += rect.height + 4f;
                    rect.width = Mathf.Max(0f, rect.width - rect.height - 4f);
                    Text.Anchor = TextAnchor.MiddleLeft;
                    Widgets.Label(rect, Text.ClampTextWithEllipsis(rect, ResolveLabel()));
                }
            }
            finally
            {
                GUI.enabled = enabled;
                GUI.color = color;
                Text.Anchor = anchor;
                Text.WordWrap = wrap;
            }
        }
    }
}
