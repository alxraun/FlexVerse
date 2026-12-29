// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_settings_dialog.csx";
const int Size = 5;
const float Width = 620f;
const float Height = 480f;
const string Scope =
    "UI pass: DoWindowContents settings dialog (vanilla native controls vs FVUI.Render declarative controls); frame: full game frame";
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;

static readonly Color Background = new Color(0.07f, 0.08f, 0.11f, 1f);
static readonly Color TextColor = new Color(0.94f, 0.95f, 0.97f, 1f);
static readonly Color MutedColor = new Color(0.66f, 0.71f, 0.79f, 1f);
static readonly Color AccentColor = new Color(0.62f, 0.86f, 0.74f, 1f);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla(SettingsModel model)
{
    var scene = new BenchScene { Name = "settings-dialog-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        BenchDraw.Label(new Rect(20f, 20f, 544f, 28f), "Settings", TextColor, GameFont.Medium, TextAnchor.MiddleLeft);
        BenchDraw.Label(new Rect(20f, 48f, 544f, 20f), "Display and notification preferences", MutedColor, GameFont.Small, TextAnchor.MiddleLeft);

        bool autoSave = model.AutoSave;
        BenchDraw.Checkbox(new Rect(20f, 84f, 24f, 24f), ref autoSave);
        if (autoSave != model.AutoSave)
        {
            model.AutoSave = autoSave;
            model.Status = "Auto-save updated";
        }
        BenchDraw.Label(new Rect(52f, 85f, 512f, 22f), "Enable auto-save", TextColor, GameFont.Small, TextAnchor.MiddleLeft);

        bool notifications = model.Notifications;
        BenchDraw.Checkbox(new Rect(20f, 124f, 24f, 24f), ref notifications);
        if (notifications != model.Notifications)
        {
            model.Notifications = notifications;
            model.Status = "Notifications updated";
        }
        BenchDraw.Label(new Rect(52f, 125f, 512f, 22f), "Show tray notifications", TextColor, GameFont.Small, TextAnchor.MiddleLeft);

        BenchDraw.Label(new Rect(20f, 164f, 120f, 24f), "Quality", TextColor, GameFont.Small, TextAnchor.MiddleLeft);
        var proposed = BenchDraw.Slider(new Rect(140f, 164f, 424f, 24f), model.Quality, 0f, 1f);
        if (!Mathf.Approximately(proposed, model.Quality))
        {
            model.Quality = proposed;
            model.Status = "Quality updated";
        }

        if (BenchDraw.Button(new Rect(316f, 214f, 120f, 36f), "Apply", Color.white))
        {
            model.Apply++;
            model.Status = $"Applied {model.Apply}";
        }
        if (BenchDraw.Button(new Rect(444f, 214f, 120f, 36f), "Cancel", Color.white))
        {
            model.Cancel++;
            model.Status = "Cancelled";
        }
        BenchDraw.Label(new Rect(20f, 268f, 544f, 24f), model.Status, AccentColor, GameFont.Small, TextAnchor.MiddleLeft);
        info.Calls = Size;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex(SettingsModel model)
{
    var key = $"bench:settings-dialog:{Guid.NewGuid():N}";
    flexKey = key;
    var autoSave = new StaticBehavior<bool> { Target = false };
    var notifications = new StaticBehavior<bool> { Target = true };
    var quality = new StaticBehavior<float> { Target = 0.35f };
    var status = new StaticBehavior<string> { Target = "Changes pending" };
    var root = new View
    {
        Key = "root",
        Width = 100f.Percent(),
        Height = 100f.Percent(),
        PaddingAll = 20f.Point(),
        FlexDirection = FlexDirections.Column,
        AlignItems = Align.Stretch,
        BackgroundColor = Background,
        Children = new WidgetList
        {
            new Label
            {
                Key = "title",
                Content = "Settings",
                Width = 100f.Percent(),
                Height = 28f.Point(),
                TextWrap = false,
                Font = GameFont.Medium,
                TextAlign = TextAnchor.MiddleLeft,
                Color = TextColor,
            },
            new Label
            {
                Key = "subtitle",
                Content = "Display and notification preferences",
                Width = 100f.Percent(),
                Height = 20f.Point(),
                TextWrap = false,
                Font = GameFont.Small,
                TextAlign = TextAnchor.MiddleLeft,
                Color = MutedColor,
            },
            new View
            {
                Key = "row-auto-save",
                Width = 100f.Percent(),
                Height = 32f.Point(),
                MarginTop = 12f.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Center,
                Children = new WidgetList
                {
                    new Checkbox
                    {
                        Key = "auto-save",
                        Checked = autoSave,
                        OnValueChange = new Action<bool>(value =>
                        {
                            autoSave.Target = value;
                            model.AutoSave = value;
                            model.Status = "Auto-save updated";
                            status.Target = model.Status;
                        }),
                    },
                    new Label
                    {
                        Key = "auto-save-label",
                        Content = "Enable auto-save",
                        FlexGrow = 1f,
                        FlexBasis = 0f.Point(),
                        MinWidth = 0f.Point(),
                        Height = 22f.Point(),
                        MarginLeft = 8f.Point(),
                        TextWrap = false,
                        Font = GameFont.Small,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = TextColor,
                    },
                },
            },
            new View
            {
                Key = "row-notifications",
                Width = 100f.Percent(),
                Height = 32f.Point(),
                MarginTop = 8f.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Center,
                Children = new WidgetList
                {
                    new Checkbox
                    {
                        Key = "notifications",
                        Checked = notifications,
                        OnValueChange = new Action<bool>(value =>
                        {
                            notifications.Target = value;
                            model.Notifications = value;
                            model.Status = "Notifications updated";
                            status.Target = model.Status;
                        }),
                    },
                    new Label
                    {
                        Key = "notifications-label",
                        Content = "Show tray notifications",
                        FlexGrow = 1f,
                        FlexBasis = 0f.Point(),
                        MinWidth = 0f.Point(),
                        Height = 22f.Point(),
                        MarginLeft = 8f.Point(),
                        TextWrap = false,
                        Font = GameFont.Small,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = TextColor,
                    },
                },
            },
            new View
            {
                Key = "row-quality",
                Width = 100f.Percent(),
                Height = 32f.Point(),
                MarginTop = 8f.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Center,
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = "quality-label",
                        Content = "Quality",
                        Width = 120f.Point(),
                        Height = 24f.Point(),
                        TextWrap = false,
                        Font = GameFont.Small,
                        TextAlign = TextAnchor.MiddleLeft,
                        Color = TextColor,
                    },
                    new HorizontalSlider
                    {
                        Key = "quality",
                        Width = 424f.Point(),
                        Height = 24f.Point(),
                        Value = quality,
                        MinValue = 0f,
                        MaxValue = 1f,
                        OnValueChange = new Action<float>(value =>
                        {
                            quality.Target = value;
                            model.Quality = value;
                            model.Status = "Quality updated";
                            status.Target = model.Status;
                        }),
                    },
                },
            },
            new View
            {
                Key = "row-buttons",
                Width = 100f.Percent(),
                Height = 40f.Point(),
                MarginTop = 20f.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Center,
                JustifyContent = Justify.FlexEnd,
                Children = new WidgetList
                {
                    new Button
                    {
                        Key = "apply",
                        Label = "Apply",
                        Width = 120f.Point(),
                        Height = 36f.Point(),
                        MarginRight = 8f.Point(),
                        OnClick = new Action(() =>
                        {
                            model.Apply++;
                            model.Status = $"Applied {model.Apply}";
                            status.Target = model.Status;
                        }),
                    },
                    new Button
                    {
                        Key = "cancel",
                        Label = "Cancel",
                        Width = 120f.Point(),
                        Height = 36f.Point(),
                        OnClick = new Action(() =>
                        {
                            model.Cancel++;
                            model.Status = "Cancelled";
                            status.Target = model.Status;
                        }),
                    },
                },
            },
            new Label
            {
                Key = "status",
                Content = status,
                Width = 100f.Percent(),
                Height = 24f.Point(),
                MarginTop = 16f.Point(),
                TextWrap = false,
                Font = GameFont.Small,
                TextAlign = TextAnchor.MiddleLeft,
                Color = AccentColor,
            },
        },
    };
    var scene = new BenchScene { Name = "settings-dialog-flex", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "settings dialog engine missing");
        Assert.Equal(16, engine.GetLayoutResults().Count, "settings dialog layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "settings root");
        Bench.AssertRect(engine, "title", new Rect(20f, 20f, 544f, 28f), 0.75f, "settings title");
        Bench.AssertRect(engine, "auto-save", new Rect(20f, 84f, 24f, 24f), 0.75f, "settings auto-save");
        Bench.AssertRect(engine, "auto-save-label", new Rect(52f, 85f, 512f, 22f), 0.75f, "settings auto-save label");
        Bench.AssertRect(engine, "quality", new Rect(140f, 164f, 424f, 24f), 0.75f, "settings quality slider");
        Bench.AssertRect(engine, "apply", new Rect(316f, 214f, 120f, 36f), 0.75f, "settings apply");
        Bench.AssertRect(engine, "cancel", new Rect(444f, 214f, 120f, 36f), 0.75f, "settings cancel");
        Bench.AssertRect(engine, "status", new Rect(20f, 268f, 544f, 24f), 0.75f, "settings status");
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = Size;
    };
    scene.DisposeAction = () =>
    {
        FVUI.Release(key);
        autoSave.Reset();
        notifications.Reset();
        quality.Reset();
        status.Reset();
    };
    return scene;
}

static async Task Interact(BenchmarkWindow host, SettingsModel model)
{
    var autoSave = host.PixelPoint(32f, 96f);
    await Rwh.Mouse.Click(autoSave.X, autoSave.Y);
    await Rwh.WaitFrames(3);
    Assert.True(model.AutoSave, "auto-save checkbox did not toggle");
    Assert.Equal("Auto-save updated", model.Status, "auto-save status");

    var notifications = host.PixelPoint(32f, 136f);
    await Rwh.Mouse.Click(notifications.X, notifications.Y);
    await Rwh.WaitFrames(3);
    Assert.False(model.Notifications, "notifications checkbox did not toggle");
    Assert.Equal("Notifications updated", model.Status, "notifications status");

    var sliderFrom = host.PixelPoint(246f, 176f);
    var sliderTo = host.PixelPoint(458f, 176f);
    await Rwh.Mouse.Drag(sliderFrom.X, sliderFrom.Y, sliderTo.X, sliderTo.Y, MouseButton.Left);
    await Rwh.WaitFrames(3);
    Bench.AssertApprox(0.75, model.Quality, 0.04, "quality slider");
    Assert.Equal("Quality updated", model.Status, "quality status");

    var apply = host.PixelPoint(376f, 232f);
    await Rwh.Mouse.Click(apply.X, apply.Y);
    await Rwh.WaitFrames(3);
    Assert.Equal(1, model.Apply, "apply click count");
    Assert.Equal("Applied 1", model.Status, "apply status");

    var cancel = host.PixelPoint(504f, 232f);
    await Rwh.Mouse.Click(cancel.X, cancel.Y);
    await Rwh.WaitFrames(3);
    Assert.Equal(1, model.Cancel, "cancel click count");
    Assert.Equal("Cancelled", model.Status, "cancel status");

    await Rwh.Mouse.Move(1, 1);
    await Rwh.WaitFrames(2);
}

var vanillaModel = new SettingsModel();
var vanillaScene = CreateVanilla(vanillaModel);
var vanillaHost = await Bench.Open(vanillaScene, "settings-dialog-vanilla");
var vanillaInitial = await vanillaHost.Shot("initial");
await Interact(vanillaHost, vanillaModel);
var vanillaAfter = await vanillaHost.Shot("after");
Bench.Close(vanillaHost);

var flexModel = new SettingsModel();
var flexScene = CreateFlex(flexModel);
var flexHost = await Bench.Open(flexScene, "settings-dialog-flex");
var flexInitial = await flexHost.Shot("initial");
await Interact(flexHost, flexModel);
var flexAfter = await flexHost.Shot("after");
Bench.Close(flexHost);

Assert.Equal(vanillaModel.AutoSave, flexModel.AutoSave, "auto-save model equivalence");
Assert.Equal(vanillaModel.Notifications, flexModel.Notifications, "notifications model equivalence");
Bench.AssertApprox(vanillaModel.Quality, flexModel.Quality, 0.02, "quality model equivalence");
Assert.Equal(vanillaModel.Apply, flexModel.Apply, "apply model equivalence");
Assert.Equal(vanillaModel.Cancel, flexModel.Cancel, "cancel model equivalence");
Assert.Equal(vanillaModel.Status, flexModel.Status, "status model equivalence");
Bench.AssertScreenshotsEqual(vanillaInitial, flexInitial, "settings dialog initial");
Bench.AssertScreenshotsEqual(vanillaAfter, flexAfter, "settings dialog after interaction");
Bench.Check("settings_dialog", Size, "semantic-equivalence", "verified", 4);

await Bench.Measure(
    "settings-dialog:5:baseline",
    Scenario,
    "settings_dialog",
    "comparison",
    "baseline",
    "vanilla",
    Size,
    Scope,
    () => CreateVanilla(new SettingsModel()),
    notes: "native IMGUI settings card with 2 checkboxes, slider, 2 buttons and status"
);
await Bench.Measure(
    "settings-dialog:5:active",
    Scenario,
    "settings_dialog",
    "comparison",
    "active",
    "flexverse",
    Size,
    Scope,
    () => CreateFlex(new SettingsModel()),
    notes: "declarative FlexVerse View/Label/Checkbox/HorizontalSlider/Button settings card"
);

sealed class SettingsModel
{
    public bool AutoSave;
    public bool Notifications = true;
    public float Quality = 0.35f;
    public int Apply;
    public int Cancel;
    public string Status = "Changes pending";
}
