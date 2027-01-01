// parents: @.frostline/graph/m-pytest-widgets.xml, @.frostline/graph/m-pytest-performance.xml
#load "../../../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;
using Verse;

const string Scenario = "widgets/textfield/performance/test_textfield_rendering.csx";
const int Count = 30;
const int Columns = 10;
const float CellWidth = 56f;
const float CellHeight = 26f;
const float Gap = 6f;
const float Pad = 16f;
const float StrideX = CellWidth + Gap;
const float StrideY = CellHeight + Gap;
const float Width = Pad * 2f + Columns * StrideX + 36f;
const float Height = Pad * 2f + 3 * StrideY + 36f;
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;
var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(1f, 1f, 1f, 1f);
string TextFor(int i) => $"Field {i:D2}";
Rect CellRect(int i) => new Rect(Pad + (i % Columns) * StrideX, Pad + (i / Columns) * StrideY, CellWidth, CellHeight);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla()
{
    var scene = new BenchScene { Name = "textfield-vanilla", Width = Width, Height = Height };
    scene.Render = (rect, info) =>
    {
        BenchDraw.Background(rect, Background);
        var oldEnabled = GUI.enabled;
        var oldColor = GUI.color;
        var oldFont = Text.Font;
        var oldAnchor = Text.Anchor;
        var style = Text.CurTextFieldStyle;
        var oldAlignment = style.alignment;
        try
        {
            GUI.enabled = true;
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleLeft;
            style.alignment = TextAnchor.MiddleLeft;
            for (var i = 0; i < Count; i++)
            {
                GUI.color = oldColor * TextColor;
                GUI.SetNextControlName($"vanilla-text-{i}");
                GUI.TextField(CellRect(i), TextFor(i), 9999, style);
            }
        }
        finally
        {
            style.alignment = oldAlignment;
            GUI.enabled = oldEnabled;
            GUI.color = oldColor;
            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
        }
        info.Calls = Count + 1;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex()
{
    var key = $"bench:textfield-rendering:{Guid.NewGuid():N}";
    flexKey = key;
    var children = new WidgetList();
    for (var i = 0; i < Count; i++)
        children.Add(new TextField
        {
            Key = $"textfield-{i}",
            Width = CellWidth.Point(),
            Height = CellHeight.Point(),
            MarginRight = Gap.Point(),
            MarginBottom = Gap.Point(),
            Value = TextFor(i),
            MaxLength = 9999,
            Font = GameFont.Small,
            TextAlign = TextAnchor.MiddleLeft,
            Color = TextColor,
            DrawTextFieldBackground = true,
            Disabled = false,
            ReadOnly = false,
            Multiline = false,
        });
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
    var scene = new BenchScene { Name = "textfield-flexverse", Width = Width, Height = Height };
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "textfield rendering engine missing");
        Assert.Equal(Count + 1, engine.GetLayoutResults().Count, "textfield layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "textfield root");
        Bench.AssertRect(engine, "textfield-0", CellRect(0), 0.75f, "textfield first");
        Bench.AssertRect(engine, $"textfield-{Count - 1}", CellRect(Count - 1), 0.75f, "textfield last");
    };
    scene.Render = (rect, info) =>
    {
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = Count + 1;
    };
    scene.DisposeAction = () => FVUI.Release(key);
    return scene;
}

var vanilla = await Bench.Open(CreateVanilla(), "textfield-vanilla");
var vanillaShot = await vanilla.Shot("initial");
Bench.Close(vanilla);
var flex = await Bench.Open(CreateFlex(), "textfield-flexverse");
var flexShot = await flex.Shot("initial");
Bench.Close(flex);
Bench.AssertScreenshotsEqual(vanillaShot, flexShot, "textfield rendering initial");
Bench.Check("textfield_rendering", Count, "semantic-equivalence", "verified", 2);

await Bench.Measure("textfield-rendering:30:baseline", Scenario, "textfield_rendering", "comparison", "baseline", "vanilla", Count,
    "UI pass: 30 native text fields on fixed grid (vanilla GUI.TextField vs FVUI.Render TextField); frame: full game frame",
    CreateVanilla, notes: "idiomatic GUI.TextField with Text.CurTextFieldStyle on fixed grid");
await Bench.Measure("textfield-rendering:30:active", Scenario, "textfield_rendering", "comparison", "active", "flexverse", Count,
    "UI pass: 30 native text fields on fixed grid (vanilla GUI.TextField vs FVUI.Render TextField); frame: full game frame",
    CreateFlex, notes: "declarative FlexVerse View wrap layout with TextField children");
Bench.Check("textfield_rendering", Count, "workload", "verified", 0);
