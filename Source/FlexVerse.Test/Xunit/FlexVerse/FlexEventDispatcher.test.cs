// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Xunit;

namespace FlexVerse.Test
{
    [Collection("Renderer GUI")]
    public class FlexEventDispatcherTests : IDisposable
    {
        private readonly WidgetEngine engine = new WidgetEngine("pointer_events");

        private sealed class Probe : Widget
        {
            public override Widget Clone()
            {
                var clone = new Probe();
                clone.CloneMembersFromDefinition(this);
                return clone;
            }

            public override IEnumerable<Widget> BuildRenderTree() => Children.Value;

            public Action<FlexEvent>? Down;
            public readonly List<string> Hover = new();

            public override void OnMouseDown(FlexEvent e) => Down?.Invoke(e);
            public override void OnMouseEnter(FlexEvent e) => Hover.Add("enter");
            public override void OnMouseLeave(FlexEvent e) => Hover.Add("leave");
        }

        private static Probe Box(params Widget[] children) =>
            new Probe
            {
                Width = 80f.Point(),
                Height = 80f.Point(),
                Children = new WidgetList(children),
            };

        private void Send(EventType type, float x) =>
            engine.EventDispatcher.ProcessEvents(
                new Event { type = type, mousePosition = new Vector2(x, 10f) }
            );

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void MouseDown_BubblesFromTargetUntilStopped(bool stop)
        {
            engine.ProcessUI(Box(Box(Box())), new Rect(0, 0, 80, 80));
            var root = (Probe)engine.GetRoot();
            var child = (Probe)engine.GetChildren(root)[0];
            var target = (Probe)engine.GetChildren(child)[0];
            var seen = new List<Widget>();
            root.Down = child.Down = target.Down = e =>
            {
                Assert.Same(target, e.Target);
                seen.Add(e.CurrentTarget);
                if (stop)
                    e.StopPropagation();
            };

            Send(EventType.MouseDown, 10f);

            Assert.Equal(stop ? new Widget[] { target } : new Widget[] { target, child, root }, seen);
        }

        [Fact]
        public void Hover_EntersAndLeavesOnlyWhenCrossingBounds()
        {
            engine.ProcessUI(Box(), new Rect(0, 0, 80, 80));
            var root = (Probe)engine.GetRoot();
            Send(EventType.MouseMove, 10f);
            Send(EventType.MouseMove, 20f);
            Assert.Equal(new[] { "enter" }, root.Hover);
            Send(EventType.MouseMove, 100f);
            Assert.Equal(new[] { "enter", "leave" }, root.Hover);
        }

        public void Dispose() => engine.Shutdown();
    }
}
