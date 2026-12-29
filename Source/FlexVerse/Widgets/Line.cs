using UnityEngine;
using Verse;

namespace FlexVerse
{
    public partial class Line : Widget
    {
        // Endpoints are fractions of the layout box.
        [Prop]
        public Behavior<Vector2> Start { get; set; } = new Vector2(0, 0.5f);

        [Prop]
        public Behavior<Vector2> End { get; set; } = new Vector2(1, 0.5f);

        [Prop]
        public Behavior<Color> Color { get; set; } = UnityEngine.Color.white;

        [Prop]
        public Behavior<float> Thickness { get; set; } = 1f;

        public Line()
        {
            Height = 1.Point();
        }

        public override void OnGUI(Rect rect)
        {
            Vector2 Point(Vector2 p) =>
                new Vector2(rect.x + p.x * rect.width, rect.y + p.y * rect.height);
            var a = Point(Start.Value);
            var b = Point(End.Value);
            float width = Thickness.Value;
            if (width <= 0)
                return;

            if (a.y == b.y)
                Widgets.DrawBoxSolid(
                    new Rect(Mathf.Min(a.x, b.x), a.y - width / 2, Mathf.Abs(b.x - a.x), width),
                    Color.Value
                );
            else if (a.x == b.x)
                Widgets.DrawBoxSolid(
                    new Rect(a.x - width / 2, Mathf.Min(a.y, b.y), width, Mathf.Abs(b.y - a.y)),
                    Color.Value
                );
            else
                Widgets.DrawLine(a, b, Color.Value, width);
        }
    }
}
