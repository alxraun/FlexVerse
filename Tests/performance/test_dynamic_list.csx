// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using System.Collections.Generic;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_dynamic_list.csx";
const int Count = 18;
const float Width = 620f;
const float Height = 500f;
const string Scope =
    "UI pass: DoWindowContents dynamic list (vanilla direct row drawing vs FVUI.Render reactive row behaviors); frame: full game frame";
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;
const float RowHeight = 20f;
const float RowGap = 2f;
const float FirstRowY = 48f;

var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(0.95f, 0.96f, 0.98f, 1f);
var SelectedColor = new Color(0.34f, 0.42f, 0.26f, 1f);
var Palette = new[]
{
    new Color(0.16f, 0.20f, 0.27f, 1f),
    new Color(0.13f, 0.17f, 0.23f, 1f),
    new Color(0.18f, 0.22f, 0.29f, 1f),
    new Color(0.12f, 0.15f, 0.20f, 1f),
};

string HeaderText(DynamicListModel model) =>
    model.Selected >= 0 ? $"Rows · selected {model.Selected:D2}" : "Rows · selected none";

string RowText(int i, int step) => $"Row {i:D2} · value {((i * 7 + step * 3) % 100):D2}";

Color RowColor(int i, int step, int selected) =>
    i == selected ? SelectedColor : Palette[(i + step) % Palette.Length];

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla(DynamicListModel model, bool auto)
{
    var scene = new BenchScene { Name = "dynamic-list-vanilla", Width = Width, Height = Height };
    var lastFrame = -1;
    scene.Render = (rect, info) =>
    {
        if (auto)
        {
            var frame = Time.frameCount;
            if (frame != lastFrame)
            {
                lastFrame = frame;
                model.Step++;
            }
        }
        BenchDraw.Background(rect, Background);
        BenchDraw.Label(new Rect(16f, 16f, 552f, 24f), HeaderText(model), TextColor, GameFont.Small, TextAnchor.MiddleLeft);
        for (var i = 0; i < Count; i++)
        {
            var rowRect = new Rect(16f, FirstRowY + i * (RowHeight + RowGap), 552f, RowHeight);
            BenchDraw.Background(rowRect, RowColor(i, model.Step, model.Selected));
            var index = i;
            if (Widgets.ButtonInvisible(rowRect, true))
                model.Selected = index;
            BenchDraw.Label(rowRect, RowText(i, model.Step), TextColor, GameFont.Small, TextAnchor.MiddleLeft);
        }
        info.Calls = Count + 1;
    };
    return scene;
}

BenchScene CreateFlex(DynamicListModel model, bool auto, out Action sync)
{
    var key = $"bench:dynamic-list:{Guid.NewGuid():N}";
    var header = new StaticBehavior<string> { Target = HeaderText(model) };
    var textBehaviors = new StaticBehavior<string>[Count];
    var colorBehaviors = new StaticBehavior<Color>[Count];
    Action syncNow = () =>
    {
        header.Target = HeaderText(model);
        for (var i = 0; i < Count; i++)
        {
            textBehaviors[i].Target = RowText(i, model.Step);
            colorBehaviors[i].Target = RowColor(i, model.Step, model.Selected);
        }
    };
    var rows = new WidgetList();
    for (var i = 0; i < Count; i++)
    {
        var index = i;
        textBehaviors[i] = new StaticBehavior<string> { Target = RowText(i, model.Step) };
        colorBehaviors[i] = new StaticBehavior<Color> { Target = RowColor(i, model.Step, model.Selected) };
        rows.Add(
            new View
            {
                Key = $"row-{i}",
                Width = 100f.Percent(),
                Height = RowHeight.Point(),
                MarginBottom = RowGap.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Center,
                BackgroundColor = colorBehaviors[i],
                OnClick = new Action(() =>
                {
                    model.Selected = index;
                    syncNow();
                }),
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = $"row-label-{i}",
                        Content = textBehaviors[i],
                        Width = 100f.Percent(),
                        Height = 100f.Percent(),
                        TextWrap = false,
                        Font = GameFont.Small,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = TextColor,
                    },
                },
            }
        );
    }
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 16f.Point(),
        FlexDirection = FlexDirections.Column,
        AlignItems = Align.Stretch,
        BackgroundColor = Background,
        Children = new WidgetList
        {
            new Label
            {
                Key = "header",
                Content = header,
                Width = 100f.Percent(),
                Height = 24f.Point(),
                MarginBottom = 8f.Point(),
                TextWrap = false,
                Font = GameFont.Small,
                TextAlign = TextAnchor.MiddleLeft,
                Color = TextColor,
            },
            new View
            {
                Key = "rows",
                Width = 100f.Percent(),
                Height = (Count * (RowHeight + RowGap) - RowGap).Point(),
                FlexDirection = FlexDirections.Column,
                AlignItems = Align.Stretch,
                Children = rows,
            },
        },
    };
    sync = syncNow;
    var scene = new BenchScene { Name = "dynamic-list-flex", Width = Width, Height = Height };
    var lastFrame = -1;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "dynamic list engine missing");
        Assert.Equal(Count * 2 + 3, engine.GetLayoutResults().Count, "dynamic list layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "dynamic root");
        Bench.AssertRect(engine, "header", new Rect(16f, 16f, 552f, 24f), 0.75f, "dynamic header");
        Bench.AssertRect(engine, "row-0", new Rect(16f, FirstRowY, 552f, RowHeight), 0.75f, "dynamic first row");
        Bench.AssertRect(
            engine,
            "row-label-0",
            new Rect(16f, FirstRowY, 552f, RowHeight),
            0.75f,
            "dynamic first label"
        );
        Bench.AssertRect(
            engine,
            $"row-{Count - 1}",
            new Rect(16f, FirstRowY + (Count - 1) * (RowHeight + RowGap), 552f, RowHeight),
            0.75f,
            "dynamic last row"
        );
    };
    scene.Render = (rect, info) =>
    {
        if (auto)
        {
            var frame = Time.frameCount;
            if (frame != lastFrame)
            {
                lastFrame = frame;
                model.Step++;
            }
        }
        syncNow();
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = Count + 1;
    };
    scene.DisposeAction = () =>
    {
        FVUI.Release(key);
        header.Reset();
        for (var i = 0; i < Count; i++)
        {
            textBehaviors[i].Reset();
            colorBehaviors[i].Reset();
        }
    };
    return scene;
}

var vanillaModel = new DynamicListModel();
var vanillaScene = CreateVanilla(vanillaModel, false);
var vanillaHost = await Bench.Open(vanillaScene, "dynamic-list-vanilla");
var vanillaInitial = await vanillaHost.Shot("initial");
var vanillaClick = vanillaHost.PixelPoint(16f + 276f, FirstRowY + 5 * (RowHeight + RowGap) + RowHeight * 0.5f);
await Rwh.Mouse.Click(vanillaClick.X, vanillaClick.Y);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(3);
Assert.Equal(5, vanillaModel.Selected, "vanilla row selection");
var vanillaAfter = await vanillaHost.Shot("selected");
Bench.Close(vanillaHost);

var flexModel = new DynamicListModel();
var flexScene = CreateFlex(flexModel, false, out var flexSync);
var flexHost = await Bench.Open(flexScene, "dynamic-list-flex");
var flexInitial = await flexHost.Shot("initial");
var flexClick = flexHost.PixelPoint(16f + 276f, FirstRowY + 5 * (RowHeight + RowGap) + RowHeight * 0.5f);
await Rwh.Mouse.Click(flexClick.X, flexClick.Y);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(3);
Assert.Equal(5, flexModel.Selected, "flex row selection");
var flexAfter = await flexHost.Shot("selected");
Bench.Close(flexHost);

Assert.Equal(HeaderText(vanillaModel), HeaderText(flexModel), "dynamic list header model");
Assert.Equal(RowText(5, vanillaModel.Step), RowText(5, flexModel.Step), "dynamic list row model");
Assert.Equal(RowColor(5, vanillaModel.Step, vanillaModel.Selected), RowColor(5, flexModel.Step, flexModel.Selected), "dynamic list color model");
Bench.AssertScreenshotsEqual(vanillaInitial, flexInitial, "dynamic list initial");
Bench.AssertScreenshotsEqual(vanillaAfter, flexAfter, "dynamic list selected");
Bench.Check("dynamic_list", Count, "semantic-equivalence", "verified", 4);

await Bench.Measure(
    "dynamic-list:18:baseline",
    Scenario,
    "dynamic_list",
    "comparison",
    "baseline",
    "vanilla",
    Count,
    Scope,
    () => CreateVanilla(new DynamicListModel(), true),
    notes: "18 rows updating text and palette each frame through direct IMGUI calls"
);
await Bench.Measure(
    "dynamic-list:18:active",
    Scenario,
    "dynamic_list",
    "comparison",
    "active",
    "flexverse",
    Count,
    Scope,
    () =>
    {
        var scene = CreateFlex(new DynamicListModel(), true, out _);
        return scene;
    },
    notes: "18 keyed View rows with reactive background/label behaviors updated each frame"
);

sealed class DynamicListModel
{
    public int Step;
    public int Selected = -1;
}
