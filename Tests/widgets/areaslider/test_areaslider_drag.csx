// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;
using Verse;

var value = new StaticBehavior<Vector2> { Target = new Vector2(0.25f, 0.25f) };
var proposals = new List<Vector2>();
var slider = new AreaSlider
{
    Key = "area",
    Width = 180f.Point(),
    Height = 180f.Point(),
    Value = value,
    XRange = new FloatRange(0f, 1f),
    YRange = new FloatRange(0f, 1f),
    Label = "Area",
    LabelColor = Color.white,
    Disabled = false,
    OnValueChange = (Action<Vector2>)(v =>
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

var host = await WidgetWindow.Open("areaslider", "drag", root);
try
{
    var instance = host.Instance<AreaSlider>("area");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 180f) < 0.5f && Mathf.Abs(layout.height - 180f) < 0.5f,
        $"AreaSlider must keep its declared size: {layout}"
    );
    Assert.True(
        Mathf.Abs(value.Value.x - 0.25f) < 0.001f
            && Mathf.Abs(value.Value.y - 0.25f) < 0.001f,
        $"initial AreaSlider value must be (0.25,0.25), got {value.Value}"
    );
    await host.Shot("initial");

    await host.Drag(
        instance,
        new Vector2(0.25f, 0.75f),
        new Vector2(0.75f, 0.25f)
    );
    Assert.True(proposals.Count > 0, "AreaSlider.OnValueChange must fire on drag");
    Assert.True(
        Mathf.Abs(value.Value.x - 0.75f) < 0.07f
            && Mathf.Abs(value.Value.y - 0.75f) < 0.07f,
        $"AreaSlider drag should propose (0.75,0.75), got {value.Value}"
    );
    Assert.True(
        (proposals[proposals.Count - 1] - value.Value).sqrMagnitude < 0.0001f,
        "last AreaSlider proposal must match the accepted owner value"
    );
    Assert.True(
        (instance.Value.Value - value.Value).sqrMagnitude < 0.0001f,
        "AreaSlider instance must read the accepted owner value"
    );
    await host.Shot("dragged");

    await host.Drag(instance, new Vector2(0.5f, 0.5f), new Vector2(1.25f, 0.5f));
    Assert.Equal(1f, value.Value.x);
    await host.Shot("captured_outside");

    instance.XRange = new FloatRange(0f, 2f);
    instance.YRange = new FloatRange(0f, 2f);
    instance.Label = "Area x2";
    instance.LabelColor = Color.yellow;
    value.Target = new Vector2(1f, 0.5f);
    await host.WaitRepaints(3);
    Assert.True(
        Mathf.Approximately(instance.XRange.Value.max, 2f)
            && Mathf.Approximately(instance.YRange.Value.max, 2f),
        "AreaSlider range props must apply"
    );
    Assert.Equal("Area x2", instance.Label.Value);
    Assert.True(instance.LabelColor.Value == Color.yellow, "LabelColor prop change must apply");
    Assert.True(
        (instance.Value.Value - new Vector2(1f, 0.5f)).sqrMagnitude < 0.0001f,
        "external AreaSlider value must apply"
    );
    await host.Shot("reranged");

    instance.Disabled = true;
    await host.WaitRepaints(3);
    Assert.True(instance.Disabled.Value, "AreaSlider.Disabled prop change must apply");
    var proposalsBeforeDisabled = proposals.Count;
    await host.Drag(
        instance,
        new Vector2(0.2f, 0.2f),
        new Vector2(0.8f, 0.8f)
    );
    Assert.Equal(proposalsBeforeDisabled, proposals.Count);
    Assert.True(
        (value.Value - new Vector2(1f, 0.5f)).sqrMagnitude < 0.0001f,
        "disabled AreaSlider must not change its owner value"
    );
    await host.Shot("disabled");
}
finally
{
    host.Close();
}
