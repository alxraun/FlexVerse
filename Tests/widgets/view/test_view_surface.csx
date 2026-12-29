// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using FlexVerse;
using UnityEngine;

var clicks = 0;
var status = new StaticBehavior<string> { Target = "idle" };
var surface = new View
{
    Key = "surface",
    Width = 220f.Point(),
    Height = 140f.Point(),
    BackgroundColor = new Color(0.16f, 0.22f, 0.34f, 1f),
    BorderColor = Color.cyan,
    BorderAll = 3f.Point(),
    BorderRadius = 18f,
    BoxShadow = new Shadow(
        new Vector2(6f, 6f),
        12f,
        2f,
        new Color(0f, 0f, 0f, 0.6f)
    ),
    OnClick = new Action(() =>
    {
        clicks++;
        status.Target = $"clicks:{clicks}";
    }),
    Children = new WidgetList
    {
        new Label
        {
            Key = "status",
            Content = status,
            Color = Color.white,
            TextAlign = TextAnchor.MiddleCenter,
            Width = 100f.Percent(),
            Height = 100f.Percent(),
        },
    },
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
    Children = new WidgetList { surface },
};

var host = await WidgetWindow.Open("view", "surface", root);
try
{
    var view = host.Instance<View>("surface");
    var initial = host.LayoutRect(view);
    Assert.True(
        Mathf.Abs(initial.width - 220f) < 0.5f && Mathf.Abs(initial.height - 140f) < 0.5f,
        $"View must keep its declared size: {initial}"
    );
    Assert.Equal("idle", status.Value);
    await host.Shot("initial");

    await host.Click(view);
    Assert.Equal(1, clicks);
    Assert.Equal("clicks:1", status.Value);
    await host.Shot("clicked");

    var restyled = new Color(0.45f, 0.18f, 0.12f, 1f);
    view.BackgroundColor = restyled;
    view.BorderColor = Color.yellow;
    view.BorderAll = 6f.Point();
    view.BorderRadius = 34f;
    view.BoxShadow = new Shadow(
        new Vector2(-4f, 10f),
        20f,
        4f,
        new Color(0f, 0f, 0f, 0.75f)
    );
    view.Disabled = true;
    await host.WaitRepaints(3);
    Assert.True(view.Disabled.Value, "View.Disabled prop change must apply");
    Assert.True(
        Mathf.Abs(view.BackgroundColor.Value.r - restyled.r) < 0.001f
            && Mathf.Abs(view.BackgroundColor.Value.b - restyled.b) < 0.001f,
        "View.BackgroundColor prop change must apply"
    );

    await host.Click(view);
    Assert.Equal(1, clicks);
    Assert.Equal("clicks:1", status.Value);
    await host.Shot("restyled_disabled");
}
finally
{
    host.Close();
}
