// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../../fixtures/widget_window.csx"

using System;
using FlexVerse;
using UnityEngine;

var textureA = GradientTextures.Linear(
    new Color(0.1f, 0.5f, 1f),
    new Color(1f, 0.3f, 0.1f),
    64
);
var textureB = GradientTextures.Radial(
    new Color(0.1f, 0.9f, 0.4f),
    new Color(0.05f, 0.1f, 0.3f),
    64
);
var image = new InspectableImage
{
    Key = "image",
    Width = 200f.Point(),
    Height = 120f.Point(),
    TextureInstance = textureA,
    ResizeMode = ImageResizeMode.ScaleToFit,
    TintColor = Color.white,
    BorderRadius = 0f,
};
var frame = new View
{
    Key = "frame",
    Width = 220f.Point(),
    Height = 140f.Point(),
    BackgroundColor = new Color(0.18f, 0.2f, 0.25f, 1f),
    BorderColor = Color.white,
    BorderAll = 1f.Point(),
    AlignItems = Align.Center,
    JustifyContent = Justify.Center,
    Children = new WidgetList { image },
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

var host = await WidgetWindow.Open("image", "visual", root);
try
{
    var instance = host.Instance<InspectableImage>("image");
    var layout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(layout.width - 200f) < 0.5f && Mathf.Abs(layout.height - 120f) < 0.5f,
        $"Image must keep its declared size: {layout}"
    );
    var resolved = instance.Resolved.Value;
    Assert.True(object.ReferenceEquals(resolved, textureA), "Image must resolve TextureInstance A");
    await host.Shot("fit");
    instance.UV = new Rect(0f, 0f, 0.5f, 1f);
    await host.WaitRepaints(2);
    Assert.Equal(0.5f, instance.UV.Value.width);
    await host.Shot("left_half");
    instance.UV = new Rect(0f, 0f, 1f, 1f);

    instance.ResizeMode = ImageResizeMode.ScaleAndCrop;
    instance.TintColor = Color.cyan;
    instance.BorderRadius = 26f;
    await host.WaitRepaints(3);
    Assert.Equal(ImageResizeMode.ScaleAndCrop, instance.ResizeMode.Value);
    Assert.True(instance.TintColor.Value == Color.cyan, "Image.TintColor prop change must apply");
    Assert.True(
        Mathf.Abs(instance.BorderRadius.Value - 26f) < 0.001f,
        "Image.BorderRadius prop change must apply"
    );
    var croppedLayout = host.LayoutRect(instance);
    Assert.True(
        Mathf.Abs(croppedLayout.width - layout.width) < 0.5f
            && Mathf.Abs(croppedLayout.height - layout.height) < 0.5f,
        "Image resize and radii must not change box layout"
    );
    await host.Shot("crop_tint_rounded");

    instance.TextureInstance = textureB;
    instance.ResizeMode = ImageResizeMode.StretchToFill;
    instance.TintColor = Color.white;
    instance.BorderRadius = 0f;
    await host.WaitRepaints(3);
    var resolvedB = instance.Resolved.Value;
    Assert.True(object.ReferenceEquals(resolvedB, textureB), "Image must resolve the replacement texture");
    Assert.False(object.ReferenceEquals(resolvedB, textureA), "Image must drop the old resolved texture");
    Assert.Equal(ImageResizeMode.StretchToFill, instance.ResizeMode.Value);
    await host.Shot("stretched_texture");
}
finally
{
    host.Close();
}
