// parents: @.frostline/graph/m-pytest-widgets.xml, @.frostline/graph/m-pytest-performance.xml
#load "../../../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

// Widget benchmark: equivalent Vanilla and FlexVerse image grids for 1 and 100 images.
// Same window, grid geometry, textures and tints; screenshots are compared before timing.

const string Scenario = "widgets/image/performance/test_image_rendering.csx";
const int Columns = 10;
const float Cell = 48f;
const float Gap = 6f;
const float Stride = Cell + Gap;
const float Pad = 16f;
const float Width = Pad + Columns * Stride + Pad + 36f;
const float Height = Width;
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;
const string Scope =
    "UI pass: 48x48 stretched tinted images on a 10-column grid (vanilla GUI.DrawTexture vs FVUI.Render Image children); frame: full game frame";

Bench.BeginScenario(Scenario);

var Textures = new[]
{
    GradientTextures.Linear(new Color(0.10f, 0.45f, 0.95f, 1f), new Color(1f, 0.35f, 0.10f, 1f), 48),
    GradientTextures.Radial(new Color(0.15f, 0.85f, 0.40f, 1f), new Color(0.05f, 0.10f, 0.35f, 1f), 48),
    GradientTextures.Linear(new Color(0.95f, 0.20f, 0.35f, 1f), new Color(1f, 0.85f, 0.15f, 1f), 48),
    GradientTextures.Linear(new Color(0.55f, 0.25f, 0.90f, 1f), new Color(0.15f, 0.80f, 0.85f, 1f), 48),
};
var Background = new Color(0.07f, 0.08f, 0.11f, 1f);

Color TintFor(int i) =>
    (i % 4) switch
    {
        0 => Color.white,
        1 => new Color(1f, 0.85f, 0.70f, 1f),
        2 => new Color(0.70f, 0.90f, 1f, 1f),
        _ => new Color(0.90f, 1.00f, 0.80f, 1f),
    };

Rect ImageRect(int i) =>
    new Rect(
        Pad + (i % Columns) * Stride,
        Pad + (i / Columns) * Stride,
        Cell,
        Cell
    );

BenchScene CreateVanilla(int count)
{
    var scene = new BenchScene
    {
        Name = $"image-{count}-vanilla",
        Width = Width,
        Height = Height,
    };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        var previousColor = GUI.color;
        try
        {
            for (var i = 0; i < count; i++)
            {
                GUI.color = TintFor(i);
                GUI.DrawTexture(
                    ImageRect(i),
                    Textures[i % Textures.Length],
                    ScaleMode.StretchToFill,
                    true
                );
            }
        }
        finally
        {
            GUI.color = previousColor;
        }
        info.Calls = count + 1;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex(int count)
{
    var key = $"bench:image-rendering:{Guid.NewGuid():N}";
    flexKey = key;
    var children = new WidgetList();
    for (var i = 0; i < count; i++)
    {
        children.Add(
            new Image
            {
                Key = $"image-{i}",
                Width = Cell.Point(),
                Height = Cell.Point(),
                MarginRight = Gap.Point(),
                MarginBottom = Gap.Point(),
                TextureInstance = Textures[i % Textures.Length],
                TintColor = TintFor(i),
                ResizeMode = ImageResizeMode.StretchToFill,
                BorderRadius = 0f,
                UV = new Rect(0f, 0f, 1f, 1f),
            }
        );
    }
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = Pad.Point(),
        FlexDirection = FlexDirections.Row,
        FlexWrap = Wrap.Wrap,
        AlignContent = Align.FlexStart,
        AlignItems = Align.FlexStart,
        BackgroundColor = Background,
        Children = children,
    };
    var scene = new BenchScene
    {
        Name = $"image-{count}-flexverse",
        Width = Width,
        Height = Height,
    };
    long layoutPasses = 0;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "image rendering engine missing");
        Assert.Equal(count + 1, engine.GetLayoutResults().Count, "image rendering layout count");
        Bench.AssertRootRect(
            engine,
            new Rect(0f, 0f, ContentWidth, ContentHeight),
            0.75f,
            "image rendering root"
        );
        Bench.AssertRect(engine, "image-0", ImageRect(0), 0.75f, "image rendering first");
        Bench.AssertRect(
            engine,
            $"image-{count - 1}",
            ImageRect(count - 1),
            0.75f,
            "image rendering last"
        );
    };
    scene.OnRecordStart = () => layoutPasses = 0;
    scene.OnRecordEnd = () =>
    {
        Assert.Equal(0L, layoutPasses, "image rendering workload must not relayout after warmup");
        var engine = FVUI.GetEngine(key);
        Assert.Equal(
            count + 1,
            engine.GetLayoutResults().Count,
            "image rendering steady layout count"
        );
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        if (info.DidLayout)
            layoutPasses++;
        info.Calls = count + 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

foreach (var count in new[] { 1, 100 })
{
    var vanillaScene = CreateVanilla(count);
    var vanillaHost = await Bench.Open(vanillaScene, $"image-{count}-vanilla");
    var vanillaShot = await vanillaHost.Shot("initial");
    Bench.Close(vanillaHost);

    var flexScene = CreateFlex(count);
    var flexHost = await Bench.Open(flexScene, $"image-{count}-flexverse");
    var flexShot = await flexHost.Shot("initial");
    Bench.Close(flexHost);

    Bench.AssertScreenshotsEqual(vanillaShot, flexShot, $"image rendering n={count}");
    Bench.Check("image_rendering", count, "semantic-equivalence", "verified", 2);
}

foreach (var count in new[] { 1, 100 })
{
    Bench.Check("image_rendering", count, "workload", "verified", 0);
    await Bench.Measure(
        $"image-rendering:{count}:baseline",
        Scenario,
        "image_rendering",
        "comparison",
        "baseline",
        "vanilla",
        count,
        Scope,
        () => CreateVanilla(count),
        notes: "idiomatic GUI.DrawTexture StretchToFill on fixed 10-column grid"
    );
    await Bench.Measure(
        $"image-rendering:{count}:active",
        Scenario,
        "image_rendering",
        "comparison",
        "active",
        "flexverse",
        count,
        Scope,
        () => CreateFlex(count),
        notes: "declarative FlexVerse View wrap layout with Image children"
    );
}
