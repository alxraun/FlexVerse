// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse;
using UnityEngine;

var text = new StaticBehavior<string> { Target = "" };
var proposals = new List<string>();
var submits = 0;
var cancels = 0;
var input = new TextField
{
    Key = "input",
    Width = 280f.Point(),
    Height = 36f.Point(),
    Value = text,
    MaxLength = 12,
    Placeholder = "Enter text",
    Validator = (Func<string, bool>)(candidate => !candidate.Contains("!")),
    OnValueChange = (Action<string>)(v =>
    {
        proposals.Add(v);
        text.Target = v;
    }),
    OnSubmit = new Action(() => submits++),
    OnCancel = new Action(() => cancels++),
    Font = GameFont.Small,
    TextAlign = TextAnchor.MiddleLeft,
    Color = Color.white,
    DrawTextFieldBackground = true,
    Disabled = false,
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
    Children = new WidgetList { input },
};

var host = await WidgetWindow.Open("textfield", "edit", root);
try
{
    var instance = host.Instance<TextField>("input");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 280f) < 0.5f && Mathf.Abs(layout.height - 36f) < 0.5f,
        $"TextField must keep its declared size: {layout}"
    );
    Assert.Equal("", text.Value);
    Assert.Equal("", instance.Value.Value);
    await host.Shot("placeholder");

    await host.Click(instance);
    await host.Type("Alpha");
    Assert.Equal("Alpha", text.Value);
    Assert.Equal("Alpha", instance.Value.Value);
    Assert.True(proposals.Count > 0, "TextField.OnValueChange must fire while typing");
    Assert.Equal("Alpha", proposals[proposals.Count - 1]);
    await host.Shot("typed");

    var proposalsBeforeRejected = proposals.Count;
    await host.Type("!");
    Assert.Equal("Alpha", text.Value);
    Assert.Equal("Alpha", instance.Value.Value);
    Assert.Equal(proposalsBeforeRejected, proposals.Count);
    Assert.False(proposals.Any(p => p.Contains("!")), "Validator must veto invalid proposals");

    text.Target = "Alpha!";
    await host.WaitRepaints(3);
    Assert.Equal("Alpha!", text.Value);
    Assert.Equal("Alpha!", instance.Value.Value);
    await host.Shot("invalid_tint");

    text.Target = "Alpha";
    await host.WaitRepaints(3);
    await host.Press(KeyCode.Return);
    Assert.Equal(1, submits);
    Assert.Equal(0, cancels);
    await host.Press(KeyCode.Escape);
    Assert.Equal(1, cancels);

    instance.Disabled = true;
    await host.WaitRepaints(3);
    Assert.True(instance.Disabled.Value, "TextField.Disabled prop change must apply");
    var proposalsBeforeDisabled = proposals.Count;
    await host.Click(instance);
    await host.Type("X");
    await host.Press(KeyCode.Return);
    Assert.Equal("Alpha", text.Value);
    Assert.Equal(proposalsBeforeDisabled, proposals.Count);
    Assert.Equal(1, submits);
    await host.Shot("disabled");

    instance.Disabled = false;
    instance.DrawTextFieldBackground = false;
    instance.Color = Color.yellow;
    instance.TextAlign = TextAnchor.MiddleRight;
    text.Target = "Flat";
    await host.WaitRepaints(3);
    Assert.False(instance.DrawTextFieldBackground.Value);
    Assert.True(instance.Color.Value == Color.yellow, "TextField.Color prop change must apply");
    Assert.Equal(TextAnchor.MiddleRight, instance.TextAlign.Value);
    Assert.Equal("Flat", instance.Value.Value);
    await host.Shot("flat_colored");
}
finally
{
    host.Close();
}
