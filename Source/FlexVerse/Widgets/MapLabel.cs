using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class MapLabel : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; } = string.Empty;

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        public MapLabel()
        {
            Height = 30.Point();
        }

        public override void OnGUI(Rect rect)
        {
            var anchor = Text.Anchor;
            var font = Text.Font;
            var color = GUI.color;
            try
            {
                Widgets.DrawStringOnMap(rect.center, Content.Value, Color.Value);
            }
            finally
            {
                GUI.color = color;
                Text.Font = font;
                Text.Anchor = anchor;
            }
        }
    }
}
