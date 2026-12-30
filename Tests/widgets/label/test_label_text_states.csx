// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using FlexVerse;
using UnityEngine;

var label = new Label
{
    Key = "label",
    Content = "Wrapped label content should occupy several lines in a narrow column.",
    Width = 100f.Percent(),
    TextWrap = true,
    TextTransform = TextTransformMode.None,
    TextOverflow = TextOverflowMode.Clip,
    TextAlign = TextAnchor.MiddleLeft,
    Color = Color.cyan,
    MarginAll = 4f.Point(),
};
var frame = new View
{
    Key = "frame",
    Width = 220f.Point(),
    PaddingAll = 10f.Point(),
    BackgroundColor = new Color(0.14f, 0.17f, 0.23f, 1f),
    BorderColor = Color.white,
    BorderAll = 1f.Point(),
    AlignItems = Align.FlexStart,
    Children = new WidgetList { label },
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
    Children = new WidgetList { frame },
};

var host = await WidgetWindow.Open("label", "text", root);
try
{
    var instance = host.Instance<Label>("label");
    var wrappedRect = host.LayoutRect(instance);
    Assert.True(wrappedRect.width > 190f, $"wrapped label should fill frame width: {wrappedRect}");
    Assert.True(wrappedRect.height > 30f, $"wrapped label should occupy multiple lines: {wrappedRect}");
    await host.Shot("wrapped");

    instance.TextTransform = TextTransformMode.Uppercase;
    instance.TextOverflow = TextOverflowMode.Ellipsis;
    instance.TextWrap = false;
    instance.TextAlign = TextAnchor.MiddleRight;
    instance.Color = Color.yellow;
    await host.WaitRepaints(3);
    var singleLineRect = host.LayoutRect(instance);
    Assert.True(
        singleLineRect.height < wrappedRect.height - 1f,
        $"unwrapped label must be shorter: wrapped={wrappedRect.height}, single={singleLineRect.height}"
    );
    Assert.Equal(TextTransformMode.Uppercase, instance.TextTransform.Value);
    Assert.False(instance.TextWrap.Value);
    Assert.Equal(TextOverflowMode.Ellipsis, instance.TextOverflow.Value);
    await host.Shot("uppercase_ellipsis");
    instance.AutoFit = true;
    await host.WaitRepaints(2);
    Assert.True(instance.AutoFit.Value, "AutoFit must apply");
    await host.Shot("auto_fit");
    instance.AutoFit = false;

    instance.Content = "ok";
    instance.TextTransform = TextTransformMode.Capitalize;
    instance.Width = Length.Auto;
    instance.Color = Color.white;
    await host.WaitRepaints(3);
    var shortRect = host.LayoutRect(instance);
    Assert.Equal("ok", instance.Content.Value);
    Assert.Equal(TextTransformMode.Capitalize, instance.TextTransform.Value);
    Assert.True(
        shortRect.width < singleLineRect.width - 20f,
        $"short auto-width label must shrink: long={singleLineRect.width}, short={shortRect.width}"
    );
    await host.Shot("short_capitalize");
}
finally
{
    host.Close();
}
