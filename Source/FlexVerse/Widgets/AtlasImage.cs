using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class AtlasImage : Widget
    {
        [Prop]
        public Behavior<Texture2D> TextureInstance { get; set; }

        [Prop]
        public Behavior<Material> Material { get; set; }

        [Prop]
        public Behavior<bool> DrawTop { get; set; } = true;

        public override void OnGUI(Rect rect)
        {
            if (TextureInstance.Value == null)
                return;

            if (Material.Value == null)
                Widgets.DrawAtlas(rect, TextureInstance.Value, DrawTop.Value);
            else
                Widgets.DrawAtlasWithMaterial(
                    rect,
                    TextureInstance.Value,
                    Material.Value,
                    DrawTop.Value
                );
        }
    }
}
