// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using FlexVerse;
using UnityEngine;

var pan = new StaticBehavior<Vector2> { Target = Vector2.zero };
var zoom = new StaticBehavior<float> { Target = 1f };
var canvas = new CanvasView
{
    Key = "canvas",
    Width = 260f.Point(),
    Height = 170f.Point(),
    Pan = pan,
    Zoom = zoom,
    MinZoom = 0.5f,
    MaxZoom = 2f,
    Children = new WidgetList
    {
        new View
        {
            Key = "board",
            Width = 520f.Point(),
            Height = 340f.Point(),
            FlexShrink = 0f,
            BackgroundColor = new Color(0.2f, 0.32f, 0.48f, 1f),
            Children = new WidgetList
            {
                new View
                {
                    Key = "corner",
                    Width = 150f.Point(),
                    Height = 110f.Point(),
                    FlexShrink = 0f,
                    BackgroundColor = new Color(0.85f, 0.55f, 0.15f, 1f),
                    Children = new WidgetList
                    {
                        new Label
                        {
                            Content = "Canvas",
                            Color = Color.black,
                            Font = GameFont.Medium,
                            TextAlign = TextAnchor.MiddleCenter,
                            Width = 150f.Point(),
                            Height = 110f.Point(),
                        },
                    },
                },
            },
        },
    },
};
var frame = new View
{
    Key = "frame",
    Width = 262f.Point(),
    Height = 172f.Point(),
    BackgroundColor = new Color(0.18f, 0.2f, 0.24f, 1f),
    BorderColor = Color.white,
    BorderAll = 1f.Point(),
    Children = new WidgetList { canvas },
};
var root = new View
{
    Key = "root",
    Width = 100f.Percent(),
    Height = 100f.Percent(),
    PaddingAll = 14f.Point(),
    BackgroundColor = new Color(0.07f, 0.08f, 0.11f, 1f),
    AlignItems = Align.Center,
    JustifyContent = Justify.Center,
    Children = new WidgetList { frame },
};

var host = await WidgetWindow.Open("canvasview", "pan-zoom", root);
try
{
    var instance = host.Instance<CanvasView>("canvas");
    var board = host.Instance<View>("board");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 260f) < 0.5f && Mathf.Abs(layout.height - 170f) < 0.5f,
        $"CanvasView must keep its declared size: {layout}"
    );
    Assert.Equal(Overflows.Hidden, instance.Overflow.Value);
    Assert.True(instance.Pan.Value == Vector2.zero, "initial canvas pan must be zero");
    Assert.True(Mathf.Abs(instance.Zoom.Value - 1f) < 0.001f, "initial canvas zoom must be 1");
    await host.Shot("initial");

    var expectedPan = new Vector2(layout.width * 0.25f, layout.height * 0.15f);
    await host.Drag(
        instance,
        new Vector2(0.3f, 0.3f),
        new Vector2(0.55f, 0.45f),
        MouseButton.Middle
    );
    var panned = instance.Pan.Value;
    Assert.True(
        (panned - expectedPan).magnitude < 5f,
        $"middle-button drag should pan by {expectedPan}, got {panned}"
    );
    Assert.True(panned.sqrMagnitude > 1f, "canvas drag must change Pan");
    Assert.True(
        Mathf.Abs(host.LayoutRect(instance).width - layout.width) < 0.5f
            && Mathf.Abs(host.LayoutRect(board).width - 520f) < 0.5f,
        "canvas pan must not change Flexbox layout sizes"
    );
    await host.Shot("panned");

    var beforeZoom = instance.Zoom.Value;
    var beforeZoomPan = instance.Pan.Value;
    var center = new Vector2(layout.width * 0.5f, layout.height * 0.5f);
    await host.Scroll(instance, 0.5f, 0.5f, 2);
    var zoomed = instance.Zoom.Value;
    var zoomedPan = instance.Pan.Value;
    Assert.True(
        Mathf.Abs(zoomed - beforeZoom) > 0.01f,
        $"wheel scroll must change canvas zoom from {beforeZoom}"
    );
    Assert.True(
        zoomed >= 0.5f && zoomed <= 2f,
        $"wheel zoom {zoomed} must stay inside MinZoom/MaxZoom"
    );
    var expectedZoomPan =
        center - (center - beforeZoomPan) * (zoomed / beforeZoom);
    Assert.True(
        (zoomedPan - expectedZoomPan).magnitude < 6f,
        $"wheel zoom must keep the pointer anchor: expected {expectedZoomPan}, got {zoomedPan}"
    );
    await host.Shot("zoomed");

    instance.SmoothZoom = true;
    await host.WaitRepaints(2);
    await host.Scroll(instance, 0.5f, 0.5f, -1);
    Assert.True(instance.Zoom.Target != zoomed, "Smooth zoom must change target");
    var deadline = Time.realtimeSinceStartup + 2f;
    while (instance.Zoom.IsUpdating && Time.realtimeSinceStartup < deadline)
    {
        var expected = center - (center - zoomedPan) * (instance.Zoom.Value / zoomed);
        Assert.True((instance.Pan.Value - expected).magnitude < 2f, "Zoom anchor drifted");
        await host.WaitRepaints(1);
    }
    Assert.False(instance.Zoom.IsUpdating, "Smooth zoom must settle");
    await host.Shot("smooth_zoom");

    instance.MinZoom = 0.75f;
    instance.MaxZoom = 1.5f;
    instance.Zoom = 3f;
    instance.Pan = new Vector2(-40f, -20f);
    await host.WaitRepaints(3);
    Assert.True(
        Mathf.Abs(instance.Zoom.Value - 3f) < 0.001f,
        "external Zoom source value must not be rewritten by clamping"
    );
    Assert.True(
        Mathf.Abs(instance.MaxZoom.Value - 1.5f) < 0.001f,
        "MaxZoom prop change must apply"
    );
    var world = host.Engine.TransformService.GetWorldMatrix(board);
    var origin = world.MultiplyPoint3x4(Vector3.zero);
    var unit = world.MultiplyPoint3x4(new Vector3(10f, 0f, 0f));
    var effectiveMax = (unit.x - origin.x) / 10f;
    Assert.True(
        Mathf.Abs(effectiveMax - 1.5f) < 0.01f,
        $"child transform must clamp to MaxZoom 1.5, got scale {effectiveMax}"
    );
    await host.Shot("clamped_max");

    instance.Zoom = 0.01f;
    await host.WaitRepaints(3);
    var worldMin = host.Engine.TransformService.GetWorldMatrix(board);
    var originMin = worldMin.MultiplyPoint3x4(Vector3.zero);
    var unitMin = worldMin.MultiplyPoint3x4(new Vector3(10f, 0f, 0f));
    var effectiveMin = (unitMin.x - originMin.x) / 10f;
    Assert.True(
        Mathf.Abs(effectiveMin - 0.75f) < 0.01f,
        $"child transform must clamp to MinZoom 0.75, got scale {effectiveMin}"
    );
    await host.Shot("clamped_min");
}
finally
{
    host.Close();
}
