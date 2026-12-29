using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class TextureRegion : Widget
    {
        [Prop]
        public Behavior<Texture2D> TextureInstance { get; set; }

        [Prop]
        public Behavior<Rect> UV { get; set; } = new Rect(0, 0, 1, 1);

        public override void OnGUI(Rect rect)
        {
            if (TextureInstance.Value != null)
                Widgets.DrawTexturePart(rect, UV.Value, TextureInstance.Value);
        }
    }
}
