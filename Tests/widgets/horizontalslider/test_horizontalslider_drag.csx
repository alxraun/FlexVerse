// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

var value = new StaticBehavior<float> { Target = 0.25f };
var proposals = new List<float>();
var slider = new HorizontalSlider
{
    Key = "slider",
    Width = 280f.Point(),
    Height = 24f.Point(),
    Value = value,
    MinValue = 0f,
    MaxValue = 1f,
    Disabled = false,
    OnValueChange = (Action<float>)(v =>
    {
        proposals.Add(v);
        value.Target = v;
    }),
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
    Children = new WidgetList { slider },
};

var host = await WidgetWindow.Open("horizontalslider", "drag", root);
try
{
    var instance = host.Instance<HorizontalSlider>("slider");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 280f) < 0.5f && Mathf.Abs(layout.height - 24f) < 0.5f,
        $"HorizontalSlider must keep its declared size: {layout}"
    );
    Assert.True(Mathf.Abs(value.Value - 0.25f) < 0.001f, "initial slider value must be 0.25");
    await host.Shot("initial");

    var expectedAfterDrag = Mathf.Clamp(
        (layout.width * 0.75f - 6f) / (layout.width - 12f),
        0f,
        1f
    );
    await host.Drag(
        instance,
        new Vector2(0.25f, 0.5f),
        new Vector2(0.75f, 0.5f)
    );
    Assert.True(proposals.Count > 0, "HorizontalSlider.OnValueChange must fire on drag");
    Assert.True(
        Mathf.Abs(value.Value - expectedAfterDrag) < 0.08f,
        $"slider drag value {value.Value} should track {expectedAfterDrag}"
    );
    Assert.True(
        Mathf.Abs(proposals[proposals.Count - 1] - value.Value) < 0.001f,
        "last slider proposal must match the accepted owner value"
    );
    Assert.True(
        Mathf.Abs(instance.Value.Value - value.Value) < 0.001f,
        "slider instance must read the accepted owner value"
    );
    await host.Shot("dragged");

    instance.MinValue = 0f;
    instance.MaxValue = 2f;
    value.Target = 1.5f;
    await host.WaitRepaints(3);
    Assert.True(Mathf.Abs(instance.MaxValue.Value - 2f) < 0.001f, "MaxValue prop change must apply");
    Assert.True(Mathf.Abs(instance.Value.Value - 1.5f) < 0.001f, "external value must apply");
    await host.Shot("reranged");
    instance.Step = 0.5f;
    await host.Drag(instance, new Vector2(0.75f, 0.5f), new Vector2(0.43f, 0.5f));
    Assert.Equal(1f, value.Value);
    await host.Shot("stepped");
    value.Target = 1.5f;
    await host.WaitRepaints(2);

    instance.Disabled = true;
    await host.WaitRepaints(3);
    Assert.True(instance.Disabled.Value, "HorizontalSlider.Disabled prop change must apply");
    var proposalsBeforeDisabled = proposals.Count;
    await host.Drag(
        instance,
        new Vector2(0.25f, 0.5f),
        new Vector2(0.9f, 0.5f)
    );
    Assert.Equal(proposalsBeforeDisabled, proposals.Count);
    Assert.True(
        Mathf.Abs(value.Value - 1.5f) < 0.001f,
        "disabled slider must not change its owner value"
    );
    await host.Shot("disabled");
}
finally
{
    host.Close();
}
