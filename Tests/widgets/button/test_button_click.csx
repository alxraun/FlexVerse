// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using FlexVerse;
using UnityEngine;

var clicks = 0;
var status = new StaticBehavior<string> { Target = "ready" };
var button = new Button
{
    Key = "button",
    Label = "Commit action",
    Width = 220f.Point(),
    Height = 44f.Point(),
    OnClick = new Action(() =>
    {
        clicks++;
        status.Target = $"clicked:{clicks}";
    }),
};
var statusLabel = new Label
{
    Key = "status",
    Content = status,
    Color = Color.white,
    TextAlign = TextAnchor.MiddleCenter,
    MarginTop = 10f.Point(),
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
    Children = new WidgetList { button, statusLabel },
};

var host = await WidgetWindow.Open("button", "click", root);
try
{
    var instance = host.Instance<Button>("button");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 220f) < 0.5f && Mathf.Abs(layout.height - 44f) < 0.5f,
        $"Button must keep its declared size: {layout}"
    );
    Assert.Equal(0, clicks);
    await host.Shot("enabled");

    await host.Click(instance);
    Assert.Equal(1, clicks);
    Assert.Equal("clicked:1", status.Value);
    await host.Shot("clicked");

    instance.Disabled = true;
    instance.Label = "Disabled action";
    await host.WaitRepaints(3);
    Assert.True(instance.Disabled.Value, "Button.Disabled prop change must apply");
    Assert.Equal("Disabled action", instance.Label.Value);
    await host.Click(instance);
    Assert.Equal(1, clicks);
    Assert.Equal("clicked:1", status.Value);
    await host.Shot("disabled");

    instance.Disabled = false;
    instance.DrawButtonBackground = false;
    instance.Label = "Flat action";
    instance.Font = GameFont.Medium;
    instance.TextAlign = TextAnchor.MiddleLeft;
    instance.Color = Color.yellow;
    await host.WaitRepaints(3);
    Assert.False(instance.DrawButtonBackground.Value);
    Assert.Equal(GameFont.Medium, instance.Font.Value);
    Assert.Equal(TextAnchor.MiddleLeft, instance.TextAlign.Value);
    await host.Click(instance);
    Assert.Equal(2, clicks);
    Assert.Equal("clicked:2", status.Value);
    await host.Shot("flat_styled");
}
finally
{
    host.Close();
}
