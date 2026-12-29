// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

var checkedState = new StaticBehavior<bool> { Target = false };
var status = new StaticBehavior<string> { Target = "unchecked" };
var proposals = new List<bool>();
var checkbox = new Checkbox
{
    Key = "checkbox",
    Checked = checkedState,
    Disabled = false,
    OnValueChange = (Action<bool>)(v =>
    {
        proposals.Add(v);
        checkedState.Target = v;
        status.Target = v ? "checked" : "unchecked";
    }),
};
var statusLabel = new Label
{
    Key = "status",
    Content = status,
    Color = Color.white,
    TextAlign = TextAnchor.MiddleLeft,
    MarginLeft = 10f.Point(),
};
var row = new View
{
    Key = "row",
    FlexDirection = FlexDirections.Row,
    AlignItems = Align.Center,
    Children = new WidgetList { checkbox, statusLabel },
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
    Children = new WidgetList { row },
};

var host = await WidgetWindow.Open("checkbox", "toggle", root);
try
{
    var instance = host.Instance<Checkbox>("checkbox");
    var layout = host.LayoutRect(instance);
    Assert.True(
        layout.width > 0f && Mathf.Abs(layout.width - layout.height) < 0.5f,
        $"Checkbox must start as a square: {layout}"
    );
    Assert.False(checkedState.Value);
    await host.Shot("unchecked");

    await host.Click(instance);
    Assert.True(checkedState.Value, "Checkbox click must propose checked=true");
    Assert.True(instance.Checked.Value, "owner-accepted Checked must reach the instance");
    Assert.Equal("checked", status.Value);
    Assert.True(proposals.Count > 0, "Checkbox.OnValueChange must fire");
    Assert.True(proposals[proposals.Count - 1], "last Checkbox proposal must be true");
    await host.Shot("checked");

    instance.Disabled = true;
    await host.WaitRepaints(3);
    Assert.True(instance.Disabled.Value, "Checkbox.Disabled prop change must apply");
    var proposalsBeforeDisabledClick = proposals.Count;
    await host.Click(instance);
    Assert.Equal(proposalsBeforeDisabledClick, proposals.Count);
    Assert.True(checkedState.Value, "disabled Checkbox must not change Checked");
    await host.Shot("disabled_checked");

    instance.Disabled = false;
    checkedState.Target = false;
    status.Target = "owner_reset";
    await host.WaitRepaints(3);
    Assert.False(instance.Checked.Value, "external Checked prop change must reach the instance");
    Assert.Equal("owner_reset", status.Value);
    await host.Shot("owner_reset");
}
finally
{
    host.Close();
}
