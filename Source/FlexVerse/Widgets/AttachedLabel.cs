using UnityEngine;
using Verse;

namespace FlexVerse
{
    // Mount at the screen root. Verse computes the anchor in screen coordinates.
    public partial class AttachedLabel : Widget
    {
        [Prop]
        public Behavior<string> Content { get; set; } = string.Empty;

        [Prop]
        public Behavior<Vector3?> WorldPosition { get; set; }

        [Prop]
        public Behavior<Vector2> Offset { get; set; } = Vector2.zero;

        public override void OnGUI(Rect rect)
        {
            var offset = Offset.Value;
            var color = GUI.color;
            try
            {
                if (WorldPosition.Value is Vector3 position)
                    Widgets.WorldAttachedLabel(position, Content.Value, offset.x, offset.y);
                else
                    Widgets.MouseAttachedLabel(Content.Value, offset.x, offset.y);
            }
            finally
            {
                GUI.color = color;
            }
        }
    }
}
