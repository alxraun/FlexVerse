// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using FlexVerse;
using UnityEngine;

var text = new StaticBehavior<string> { Target = "" };
int submits = 0, edits = 0;
var field = new TextField
{
    Key = "editor",
    Height = 100.Point(),
    Width = 300.Point(),
    Multiline = true,
    TextAlign = TextAnchor.UpperLeft,
    Value = text,
    OnValueChange = (Action<string>)(v => { edits++; text.Target = v; }),
    OnSubmit = (Action)(() => submits++),
};
var root = new View
{
    Key = "root",
    Width = 100.Percent(),
    Height = 100.Percent(),
    AlignItems = Align.Center,
    JustifyContent = Justify.Center,
    Children = new WidgetList { field },
};
var host = await WidgetWindow.Open("textfield", "multiline", root);
try
{
    var editor = host.Instance<TextField>("editor");
    await host.Click(editor);
    await host.Type("one");
    await host.Press(KeyCode.Return);
    await host.Type("two");
    Assert.Equal("one\ntwo", text.Value);
    Assert.Equal(0, submits);
    await host.Shot("lines");
    var before = edits;
    editor.ReadOnly.Target = true;
    await host.Type("x");
    Assert.Equal(before, edits);
    Assert.Equal("one\ntwo", text.Value);
    await host.Shot("readonly");
}
finally
{
    host.Close();
}
