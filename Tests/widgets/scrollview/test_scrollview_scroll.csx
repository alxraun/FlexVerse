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
var scroll = new InspectableScrollView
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
    var instance = host.Instance<InspectableScrollView>("scroll");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 240f) < 0.5f && Mathf.Abs(layout.height - 160f) < 0.5f,
        $"ScrollView must keep its declared size: {layout}"
    );

    instance.SetPosition(new StaticBehavior<Vector2> { Target = new Vector2(0f, 80f) });
    await host.WaitRepaints(3);
    var initial = instance.Position.Value;
    Assert.True(
        Mathf.Abs(initial.y - 80f) < 0.5f,
        $"seeded ScrollPosition must be 80, got {initial}"
    );
    Assert.Equal(0, observed.Count);
    await host.Shot("initial");

    await host.Scroll(instance, 0.5f, 0.5f, 2);
    var scrolled = instance.Position.Value;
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
        instance.BorderAll.Value.unit == Unit.Point
            && Mathf.Abs(instance.BorderAll.Value.value - 6f) < 0.001f,
        "ScrollView.BorderAll prop change must apply"
    );
    Assert.True(instance.Color.Value == Color.yellow, "ScrollView.Color prop change must apply");
    await host.Shot("restyled");
}
finally
{
    host.Close();
}
