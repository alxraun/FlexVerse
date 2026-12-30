// parents: @.frostline/graph/m-scroll-view-widget.xml

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityStubs.Gui;
using Verse;

namespace FlexVerse
{
    public partial class ScrollView : Widget
    {
        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<bool> Disabled { get; set; } = false;

        [Prop]
        public Behavior<bool> ScrollHorizontal { get; set; } = false;

        [Prop]
        public Behavior<bool> ScrollVertical { get; set; } = true;

        [Prop]
        public Behavior<Action<Vector2>> OnScroll { get; set; }

        [Prop]
        public Behavior<Color> BackgroundColor { get; set; }

        [Prop]
        public Behavior<Color> Color { get; set; }

        [Prop]
        public Behavior<bool> ShowScrollbars { get; set; } = false;

        [Prop]
        public Behavior<bool> SmoothScroll { get; set; } = false;

        [Prop]
        public Behavior<float> WheelStep { get; set; } = 42f;

        [Prop]
        public Behavior<bool> AutoFadeScrollbars { get; set; } = false;

        private const float IdleOpacity = .18f;
        private const float FadeDelay = .75f;
        private const float FadeDuration = .2f;
        private float _lastActivity = float.NegativeInfinity;
        private Vector2 _maximum;
        private Vector2 _reportedPosition;
        private bool _horizontal;
        private bool _vertical;
        private bool _smooth;

        public override void OnMount()
        {
            Watch.ScrollPosition.OnUpdate += _ => ReportPosition();
            Watch.ScrollPosition.OnComplete += ReportPosition;
        }

        private void ReportPosition()
        {
            var position = ScrollPosition.Value;
            if (position == _reportedPosition)
                return;
            _reportedPosition = position;
            _lastActivity = Time.realtimeSinceStartup;
            OnScroll.Value?.Invoke(position);
        }

        private Vector2 ClampPosition(Vector2 position) =>
            !_cachesAreValid
                ? position
                : new Vector2(
                    Mathf.Clamp(position.x, 0f, _maximum.x),
                    Mathf.Clamp(position.y, 0f, _maximum.y)
                );

        private void ResetMotion(Vector2 position, Vector2 target)
        {
            _smooth = SmoothScroll.Value;
            if (_smooth)
                ScrollPosition = Spring.FromTo(
                    position,
                    target,
                    Vector2.zero,
                    1600f,
                    80f,
                    restThreshold: .1f
                );
            else
                ScrollPosition = target;
            ReportPosition();
        }

        public virtual void ScrollTo(Vector2 position)
        {
            var target = ClampPosition(position);
            if (_smooth != SmoothScroll.Value)
                ResetMotion(ScrollPosition.Value, target);
            else
                ScrollPosition.Target = target;
        }

        public void StopScrolling() => ResetMotion(ScrollPosition.Value, ScrollPosition.Value);

        public void Reveal(Widget widget)
        {
            if (!_cachesAreValid || widget == null)
                return;
            var ancestor = widget;
            while (ancestor != null && ancestor != this)
                ancestor = Engine.GetParent(ancestor);
            if (ancestor == null || widget == this)
                return;
            var transform = Engine.TransformService;
            var screen = transform.ToScreen(widget);
            if (
                !transform.TryToLocal(this, screen.min, out var min)
                || !transform.TryToLocal(this, screen.max, out var max)
            )
                return;
            var bounds = new Rect(min, max - min);
            var viewport = Engine.ClipService.GetLocalChildrenClip(this);
            var delta = new Vector2(
                bounds.xMin < viewport.xMin
                    ? bounds.xMin - viewport.xMin
                    : Mathf.Max(0f, bounds.xMax - viewport.xMax),
                bounds.yMin < viewport.yMin
                    ? bounds.yMin - viewport.yMin
                    : Mathf.Max(0f, bounds.yMax - viewport.yMax)
            );
            if (delta != Vector2.zero)
                ScrollTo(ScrollPosition.Value + delta);
        }

        public override void OnScrollWheel(FlexEvent e)
        {
            if (!_cachesAreValid || Disabled.Value)
                return;
            var delta = e.ScrollDelta * Mathf.Max(0f, WheelStep.Value);
            if (
                ScrollHorizontal.Value
                && (!ScrollVertical.Value || (e.Modifiers & EventModifiers.Shift) != 0)
            )
                delta = new Vector2(delta.x + delta.y, 0f);
            var current = ScrollPosition.Value;
            var target = ScrollPosition.Target;
            // Reverse immediately instead of working through queued wheel ticks.
            bool reverseX = delta.x * (target.x - current.x) < 0f;
            bool reverseY = delta.y * (target.y - current.y) < 0f;
            if (reverseX || reverseY)
            {
                if (reverseX)
                    target.x = current.x;
                if (reverseY)
                    target.y = current.y;
                ResetMotion(current, ClampPosition(target + delta));
            }
            else
                ScrollTo(target + delta);
            e.StopPropagation();
        }

        private const float BarWidth = 16f;
        private bool _draggingBar;
        private IGuiBackend _clipBackend;

        // Match UnityStubs GUI.HandleScrollbars. Native BeginScrollView still owns
        // pointer input, including the grab offset inside the thumb.
        private void DrawFadingBars(IGuiBackend backend, Rect viewport)
        {
            float opacity = Mathf.Lerp(
                1f,
                IdleOpacity,
                Mathf.Clamp01(
                    (Time.realtimeSinceStartup - _lastActivity - FadeDelay) / FadeDuration
                )
            );
            var track = new Color(.07f, .07f, .08f, .9f);
            var thumb = new Color(.62f, .62f, .64f, .95f * opacity);
            var position = ScrollPosition.Value;
            if (_maximum.y > 0f)
            {
                float height = Mathf.Max(
                    20f,
                    viewport.height * (viewport.height / _cachedContentViewRect.height)
                );
                float y = viewport.y + position.y / _maximum.y * (viewport.height - height);
                float x = viewport.xMax - BarWidth;
                backend.FillRect(new Rect(x, viewport.y, BarWidth, viewport.height), track);
                backend.FillRectRounded(new Rect(x + 2f, y, 12f, height), thumb, 6f);
            }
            if (_maximum.x > 0f)
            {
                float width = Mathf.Max(
                    20f,
                    viewport.width * (viewport.width / _cachedContentViewRect.width)
                );
                float x = viewport.x + position.x / _maximum.x * (viewport.width - width);
                float y = viewport.yMax - BarWidth;
                backend.FillRect(new Rect(viewport.x, y, viewport.width, BarWidth), track);
                backend.FillRectRounded(new Rect(x, y + 2f, width, 12f), thumb, 6f);
            }
        }

        private void UpdateBarActivity(Rect viewport)
        {
            var e = Event.current;
            if (e == null)
                return;
            var mouse = e.mousePosition;
            bool over =
                viewport.Contains(mouse)
                && (
                    (_maximum.y > 0f && mouse.x >= viewport.xMax - BarWidth)
                    || (_maximum.x > 0f && mouse.y >= viewport.yMax - BarWidth)
                );
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                _draggingBar = over && !Disabled.Value;
                if (_draggingBar && ScrollPosition.IsUpdating)
                    StopScrolling();
            }
            if (e.type is EventType.MouseUp or EventType.Ignore or EventType.MouseLeaveWindow)
                _draggingBar = false;
            if (ScrollPosition.IsUpdating || over || _draggingBar)
                _lastActivity = Time.realtimeSinceStartup;
        }

        [State]
        public Behavior<Vector2> ScrollPosition { get; set; } = Vector2.zero;

        protected Rect _cachedScrollViewViewport;
        protected Rect _cachedContentViewRect;
        private bool _cachesAreValid = false;

        public ScrollView()
        {
            FlexDirection = FlexDirections.Column;
            AlignItems = Align.Stretch;
            FlexGrow = 1;
            FlexShrink = 0;
            FlexBasis = 0.Point();
            Overflow = Overflows.Scroll;
        }

        protected override Matrix4x4 GetChildrenTransform()
        {
            var scroll = ScrollPosition.Value;
            return Matrix4x4.Translate(new Vector3(-scroll.x, -scroll.y, 0f));
        }

        public override IEnumerable<Widget> BuildRenderTree()
        {
            return (Children.Value != default) ? Children.Value : Enumerable.Empty<Widget>();
        }

        public override void OnGUI(Rect calculatedRect)
        {
            DrawBackgroundAndBorder(calculatedRect);

            if (!string.IsNullOrEmpty(Tooltip.Value))
            {
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
            }
        }

        public override ChildrenGuiSpace BeginChildrenGUI(Rect calculatedRect, Rect viewport)
        {
            if (
                Engine.DidLayoutCalculationHappenThisCycle
                || _horizontal != ScrollHorizontal.Value
                || _vertical != ScrollVertical.Value
                || !_cachesAreValid
                || viewport != _cachedScrollViewViewport
            )
            {
                _cachedScrollViewViewport = viewport;
                _cachedContentViewRect = CalculateContentRect(
                    viewport,
                    Engine.GetLayoutResults(),
                    calculatedRect
                );
                _horizontal = ScrollHorizontal.Value;
                _vertical = ScrollVertical.Value;
                _maximum = new Vector2(
                    Mathf.Max(0f, _cachedContentViewRect.width - viewport.width),
                    Mathf.Max(0f, _cachedContentViewRect.height - viewport.height)
                );
                _cachesAreValid = true;
            }

            var position = ClampPosition(ScrollPosition.Value);
            var target = ClampPosition(ScrollPosition.Target);
            if (
                position != ScrollPosition.Value
                || target != ScrollPosition.Target
                || _smooth != SmoothScroll.Value
            )
                ResetMotion(position, target);

            bool bars = ShowScrollbars.Value && (_maximum.x > 0f || _maximum.y > 0f);
            if (bars)
                UpdateBarActivity(viewport);
            else
                _draggingBar = false;
            bool customPaint =
                bars
                && AutoFadeScrollbars.Value
                && Event.current?.type == EventType.Repaint
                && GuiBackend.Current != null;
            var next = ScrollPosition.Value;
            Widgets.BeginScrollView(
                viewport,
                ref next,
                _cachedContentViewRect,
                bars && !customPaint
            );
            try
            {
                if (!Disabled.Value && next != ScrollPosition.Value)
                {
                    next = ClampPosition(next);
                    ResetMotion(next, next);
                }
                if (customPaint)
                {
                    // Without native bars BeginScrollView leaves the full viewport
                    // open. Reserve the same strips in scrolled content coordinates.
                    var size = viewport.size;
                    if (_maximum.y > 0f)
                        size.x = Mathf.Max(0f, size.x - BarWidth);
                    if (_maximum.x > 0f)
                        size.y = Mathf.Max(0f, size.y - BarWidth);
                    GuiBackend.Current.PushClipRect(new Rect(next, size));
                    _clipBackend = GuiBackend.Current;
                }

                return new ChildrenGuiSpace(
                    viewport.position,
                    appliesChildrenTransform: true,
                    clipsChildren: true
                );
            }
            catch
            {
                EndChildrenGUI();
                throw;
            }
        }

        public override void EndChildrenGUI()
        {
            var backend = _clipBackend;
            _clipBackend = null;
            try
            {
                backend?.PopClipRect();
            }
            finally
            {
                Widgets.EndScrollView();
            }
            if (backend != null)
                DrawFadingBars(backend, _cachedScrollViewViewport);
        }

        private void DrawBackgroundAndBorder(Rect calculatedRect)
        {
            if (BackgroundColor.Value != default)
            {
                Widgets.DrawBoxSolid(calculatedRect, BackgroundColor.Value);
            }

            if (BorderAll.Value.unit == Unit.Point && BorderAll.Value.value > 0)
            {
                Color borderColor =
                    (Color.Value != default) ? Color.Value : UnityEngine.Color.white;
                var originalColor = GUI.color;
                GUI.color = borderColor;
                Widgets.DrawBox(calculatedRect, (int)BorderAll.Value.value);
                GUI.color = originalColor;
            }
        }

        protected Rect CalculateContentRect(
            Rect scrollViewViewport,
            IReadOnlyDictionary<Widget, Rect> layoutResults,
            Rect calculatedRect
        )
        {
            float maxContentWidth = 0;
            float maxContentHeight = 0;

            var absoluteRect = layoutResults[this];
            var absoluteViewportOrigin =
                absoluteRect.position + scrollViewViewport.position - calculatedRect.position;

            var children = Engine.GetChildren(this);
            for (int i = 0; i < children.Count; i++)
            {
                var childInstance = children[i];
                if (
                    childInstance != null
                    && layoutResults.TryGetValue(childInstance, out Rect childGlobalRect)
                )
                {
                    float childRelativeXMin = childGlobalRect.xMin - absoluteViewportOrigin.x;
                    float childRelativeYMin = childGlobalRect.yMin - absoluteViewportOrigin.y;

                    float childExtentRight = childRelativeXMin + childGlobalRect.width;
                    float childExtentBottom = childRelativeYMin + childGlobalRect.height;

                    if (childExtentRight > maxContentWidth)
                        maxContentWidth = childExtentRight;
                    if (childExtentBottom > maxContentHeight)
                        maxContentHeight = childExtentBottom;
                }
            }

            var node = Engine.GetNode(this);
            if (ScrollHorizontal.Value)
                maxContentWidth = Mathf.Max(
                    scrollViewViewport.width,
                    maxContentWidth + node.LayoutGetPadding(Edge.Right)
                );
            else
                maxContentWidth = scrollViewViewport.width;

            if (ScrollVertical.Value)
                maxContentHeight = Mathf.Max(
                    scrollViewViewport.height,
                    maxContentHeight + node.LayoutGetPadding(Edge.Bottom)
                );
            else
                maxContentHeight = scrollViewViewport.height;

            return new Rect(0, 0, maxContentWidth, maxContentHeight);
        }
    }
}
