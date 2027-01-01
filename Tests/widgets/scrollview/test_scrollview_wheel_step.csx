// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using FlexVerse;
using UnityEngine;

// Records the product default wheel step and confirms the equivalent configured step
// against real RWH wheel input. Waylith's native scroll view scrolls 40 px per delta unit.

var rows = new WidgetList();
for (var i = 0; i < 12; i++)
{
    rows.Add(
        new Label
        {
            Key = $"row-{i}",
            Content = $"Row {i + 1}",
            Width = 100f.Percent(),
            Height = 35f.Point(),
        }
    );
}
var content = new View
{
    Key = "content",
    Width = 100f.Percent(),
    Height = 420f.Point(),
    FlexShrink = 0f,
    Children = rows,
};
var scroll = new ProbeScrollView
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

var host = await WidgetWindow.Open("scrollview", "wheel_step", root, width: 320f, height: 220f);
try
{
    var instance = host.Instance<ProbeScrollView>("scroll");
    Assert.Equal(42f, instance.WheelStep.Value, "ScrollView default WheelStep");
    instance.ShowScrollbars = false;
    await host.WaitRepaints(2);

    await host.Scroll(instance, 0.5f, 0.5f, 2);
    Assert.True(instance.WheelEvents > 0 && instance.WheelDeltaY != 0f, "wheel input must be observed");
    var defaultDelta = instance.ScrollPosition.Value.y;
    var expectedDefault = instance.WheelDeltaY * 42f;
    Assert.True(
        Mathf.Abs(defaultDelta - expectedDefault) <= 0.75f,
        $"default WheelStep semantics: expected {expectedDefault}, got {defaultDelta}"
    );

    instance.ScrollTo(Vector2.zero);
    await host.WaitRepaints(2);
    instance.WheelEvents = 0;
    instance.WheelDeltaY = 0f;
    instance.WheelStep = 40f;
    await host.WaitRepaints(2);
    await host.Scroll(instance, 0.5f, 0.5f, 2);
    Assert.True(instance.WheelEvents > 0 && instance.WheelDeltaY != 0f, "wheel input must be observed after reconfigure");
    var configuredDelta = instance.ScrollPosition.Value.y;
    var expectedConfigured = instance.WheelDeltaY * 40f;
    Assert.True(
        Mathf.Abs(configuredDelta - expectedConfigured) <= 0.75f,
        $"configured WheelStep semantics: expected {expectedConfigured}, got {configuredDelta}"
    );
}
finally
{
    host.Close();
}

class ProbeScrollView : ScrollView
{
    public int WheelEvents;
    public float WheelDeltaY;

    public override void OnScrollWheel(FlexEvent e)
    {
        WheelEvents++;
        WheelDeltaY += e.ScrollDelta.y;
        base.OnScrollWheel(e);
    }
}
