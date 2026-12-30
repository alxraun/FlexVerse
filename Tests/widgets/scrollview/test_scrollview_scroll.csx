// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

var observed = new List<Vector2>();
var rows = new WidgetList();
var colors = new[]
{
    new Color(0.55f, 0.22f, 0.22f, 1f),
    new Color(0.22f, 0.55f, 0.28f, 1f),
    new Color(0.22f, 0.36f, 0.62f, 1f),
    new Color(0.58f, 0.48f, 0.2f, 1f),
    new Color(0.46f, 0.25f, 0.58f, 1f),
    new Color(0.2f, 0.55f, 0.55f, 1f),
};
for (var i = 0; i < colors.Length; i++)
{
    rows.Add(
        new View
        {
            Key = $"row-{i}",
            Width = 100f.Percent(),
            Height = 70f.Point(),
            FlexShrink = 0f,
            BackgroundColor = colors[i],
            Children = new WidgetList
            {
                new Label
                {
                    Content = $"Row {i + 1}",
                    Color = Color.white,
                    TextAlign = TextAnchor.MiddleCenter,
                    Width = 100f.Percent(),
                    Height = 100f.Percent(),
                },
            },
        }
    );
}
var content = new View
{
    Key = "content",
    Width = 100f.Percent(),
    Height = 420f.Point(),
    FlexShrink = 0f,
    FlexDirection = FlexDirections.Column,
    Children = rows,
};
var scroll = new ScrollView
{
    Key = "scroll",
    Width = 240f.Point(),
    Height = 160f.Point(),
    FlexGrow = 0f,
    FlexShrink = 0f,
    FlexBasis = Length.Auto,
    ScrollHorizontal = false,
    ScrollVertical = true,
    BackgroundColor = new Color(0.1f, 0.12f, 0.16f, 1f),
    BorderAll = 2f.Point(),
    Color = Color.cyan,
    OnScroll = (Action<Vector2>)(value => observed.Add(value)),
    Children = new WidgetList { content },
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
    Children = new WidgetList { scroll },
};

var host = await WidgetWindow.Open("scrollview", "scroll", root);
try
{
    var instance = host.Instance<ScrollView>("scroll");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 240f) < 0.5f && Mathf.Abs(layout.height - 160f) < 0.5f,
        $"ScrollView must keep its declared size: {layout}"
    );

    instance.ShowScrollbars = true;
    instance.ScrollTo(new Vector2(0f, 80f));
    await host.WaitRepaints(3);
    var initial = instance.ScrollPosition.Value;
    Assert.True(
        Mathf.Abs(initial.y - 80f) < 0.5f,
        $"seeded ScrollPosition must be 80, got {initial}"
    );
    Assert.Equal(initial, observed[observed.Count - 1]);
    observed.Clear();
    await host.Shot("initial");

    await host.Scroll(instance, 0.5f, 0.5f, 2);
    var scrolled = instance.ScrollPosition.Value;
    Assert.True(
        (scrolled - initial).sqrMagnitude > 0.25f,
        $"native wheel scroll must change ScrollPosition: {initial} -> {scrolled}"
    );
    Assert.True(observed.Count > 0, "ScrollView.OnScroll must fire for native wheel scroll");
    Assert.True(
        (observed[observed.Count - 1] - scrolled).sqrMagnitude < 0.01f,
        "last OnScroll value must match ScrollPosition"
    );
    await host.Shot("scrolled");

    instance.BackgroundColor = new Color(0.22f, 0.13f, 0.1f, 1f);
    instance.BorderAll = 6f.Point();
    instance.Color = Color.yellow;
    await host.WaitRepaints(3);
    Assert.True(
        instance.BackgroundColor.Value.r > 0.21f,
        "ScrollView.BackgroundColor prop change must apply"
    );
    Assert.True(
        instance.BorderAll.Value.Unit == Unit.Point
            && Mathf.Abs(instance.BorderAll.Value.Value - 6f) < 0.001f,
        "ScrollView.BorderAll prop change must apply"
    );
    Assert.True(instance.Color.Value == Color.yellow, "ScrollView.Color prop change must apply");
    await host.Shot("restyled");

    instance.AutoFadeScrollbars = true;
    await host.WaitRepaints(2);
    await host.Shot("fade_enabled");
    instance.SmoothScroll = true;
    instance.WheelStep = 24f;
    await host.WaitRepaints(2);
    observed.Clear();
    instance.ScrollTo(new Vector2(0f, 180f));
    Assert.True(instance.ScrollPosition.IsUpdating, "ScrollTo should start motion");
    await host.WaitRepaints(3);
    instance.StopScrolling();
    var stopped = instance.ScrollPosition.Value;
    await host.WaitRepaints(3);
    Assert.Equal(stopped, instance.ScrollPosition.Value);
    instance.ScrollTo(new Vector2(0f, 10000f));
    var deadline = Time.realtimeSinceStartup + 2f;
    while (instance.ScrollPosition.IsUpdating && Time.realtimeSinceStartup < deadline)
        await host.WaitRepaints(1);
    Assert.False(instance.ScrollPosition.IsUpdating, "Spring must settle");
    Assert.True(observed.Count > 2, "OnScroll should report intermediate positions");
    Assert.Equal(instance.ScrollPosition.Value, observed[observed.Count - 1]);
    await host.Shot("active");
    var start = Time.realtimeSinceStartup;
    while (Time.realtimeSinceStartup - start < 1.1f)
        await host.WaitRepaints(1);
    await host.Shot("faded");
    var bottom = instance.ScrollPosition.Value.y;
    await host.Drag(instance, new Vector2(.94f, .68f), new Vector2(.94f, .48f));
    // Start near the top of the thumb. Recentring on press would add ~20 px to this drag.
    float travel = layout.height - 12f - Mathf.Max(20f, (layout.height - 12f) * (layout.height - 12f) / 420f);
    float expected = bottom - .2f * layout.height * bottom / travel;
    Assert.True(Mathf.Abs(instance.ScrollPosition.Value.y - expected) < 5f,
        $"Thumb must preserve grab offset: expected {expected}, got {instance.ScrollPosition.Value.y}");
    Assert.Equal(instance.ScrollPosition.Value, instance.ScrollPosition.Target);
    await host.Shot("thumb_drag");
    instance.Reveal(host.Instance<View>("row-0"));
    Assert.Equal(Vector2.zero, instance.ScrollPosition.Target);
    await host.WaitRepaints(3);
    await host.Shot("reveal");

    instance.SmoothScroll = false;
    instance.ScrollHorizontal = true;
    instance.ScrollVertical = false;
    host.Instance<View>("content").Width = 540f.Point();
    await host.WaitRepaints(3);
    instance.ScrollTo(new Vector2(90f, 0f));
    Assert.Equal(90f, instance.ScrollPosition.Value.x);
    await host.Shot("horizontal_active");
    start = Time.realtimeSinceStartup;
    while (Time.realtimeSinceStartup - start < 1.1f)
        await host.WaitRepaints(1);
    await host.Shot("horizontal_faded");
    await host.Drag(instance, new Vector2(.21f, .91f), new Vector2(.41f, .91f));
    float expectedX = 90f + .2f * layout.width * 540f / (layout.width - 12f);
    Assert.True(Mathf.Abs(instance.ScrollPosition.Value.x - expectedX) < 5f,
        $"Horizontal thumb grab offset: expected {expectedX}, got {instance.ScrollPosition.Value.x}");
    await host.Shot("horizontal_drag");
}
finally
{
    host.Close();
}
