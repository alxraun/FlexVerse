// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using FlexVerse;
using UnityEngine;

var boxes = new WidgetList();
for (int i = 0; i < 4; i++)
{
    var state = new StaticBehavior<bool> { Target = false };
    boxes.Add(new Checkbox
    {
        Key = $"box-{i}",
        Checked = state,
        Disabled = i == 2,
        Paintable = true,
        OnValueChange = (Action<bool>)(v => state.Target = v),
    });
}
var root = new View
{
    Key = "root",
    Width = 100.Percent(),
    Height = 100.Percent(),
    FlexDirection = FlexDirections.Column,
    AlignItems = Align.Center,
    JustifyContent = Justify.Center,
    Children = boxes,
};
var host = await WidgetWindow.Open("checkbox", "paint", root);
try
{
    await host.Shot("initial");
    await host.Drag("box-0", new Vector2(0.5f, 0.25f), new Vector2(0.5f, 3.5f));
    for (int i = 0; i < 4; i++)
        Assert.Equal(i != 2, host.Instance<Checkbox>($"box-{i}").Checked.Value);
    await host.Shot("painted");
}
finally
{
    host.Close();
}
