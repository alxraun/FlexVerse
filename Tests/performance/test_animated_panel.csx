// parents: @.frostline/graph/m-pytest-performance.xml
#load "../fixtures/benchmark.csx"

using System;
using FlexVerse;
using UnityEngine;

const string Scenario = "performance/test_animated_panel.csx";
const int Size = 4;
const float Width = 620f;
const float Height = 460f;
const float FixedPhase = 0.35f;
const float StepDelta = 1f / 60f;
const string Scope =
    "UI pass: DoWindowContents animated panel (vanilla math/draw vs FVUI.Render Tween projections, reactive color/translate/phase label); frame: full game frame";
const float ContentWidth = Width - 36f;
const float ContentHeight = Height - 36f;

var Background = new Color(0.07f, 0.08f, 0.11f, 1f);
var TextColor = new Color(0.95f, 0.96f, 0.98f, 1f);
var MutedColor = new Color(0.70f, 0.75f, 0.82f, 1f);
var BaseColors = new[]
{
    new Color(0.18f, 0.30f, 0.46f, 1f),
    new Color(0.36f, 0.24f, 0.40f, 1f),
    new Color(0.22f, 0.38f, 0.30f, 1f),
    new Color(0.42f, 0.34f, 0.18f, 1f),
};
var HighlightColors = new[]
{
    new Color(0.48f, 0.72f, 0.94f, 1f),
    new Color(0.86f, 0.60f, 0.92f, 1f),
    new Color(0.56f, 0.86f, 0.64f, 1f),
    new Color(0.94f, 0.78f, 0.48f, 1f),
};

string PhaseText(float phase) => $"Phase {phase:0.00}";
float CardOffset(float phase) => Mathf.Round(Mathf.Sin(phase * Mathf.PI * 2f) * 8f);
Color CardColor(int index, float phase) => Color.Lerp(BaseColors[index], HighlightColors[index], phase);
Rect CardRect(int index, float offsetY) => new Rect(16f + index * 120f, 132f + offsetY, 110f, 100f);

Bench.BeginScenario(Scenario);

BenchScene CreateVanilla(AnimatedModel model, bool auto)
{
    var scene = new BenchScene { Name = "animated-panel-vanilla", Width = Width, Height = Height };
    var lastFrame = -1;
    var direction = 1f;
    scene.Render = (rect, info) =>
    {
        if (auto)
        {
            var frame = Time.frameCount;
            if (frame != lastFrame)
            {
                lastFrame = frame;
                model.Phase += direction * StepDelta / 2f;
                if (model.Phase >= 1f)
                {
                    model.Phase = 1f;
                    direction = -1f;
                }
                else if (model.Phase <= 0f)
                {
                    model.Phase = 0f;
                    direction = 1f;
                }
            }
        }
        BenchDraw.Background(rect, Background);
        BenchDraw.Label(new Rect(16f, 16f, 552f, 24f), "Animated panel", TextColor, GameFont.Medium, TextAnchor.MiddleLeft);
        BenchDraw.Label(new Rect(16f, 40f, 552f, 20f), PhaseText(model.Phase), MutedColor, GameFont.Small, TextAnchor.MiddleLeft);

        var motion = model.Motion;
        BenchDraw.Checkbox(new Rect(16f, 72f, 24f, 24f), ref motion);
        if (motion != model.Motion)
            model.Motion = motion;
        BenchDraw.Label(new Rect(48f, 73f, 520f, 22f), "Motion", TextColor, GameFont.Small, TextAnchor.MiddleLeft);

        var offset = CardOffset(model.Phase);
        for (var i = 0; i < Size; i++)
        {
            var card = CardRect(i, offset);
            BenchDraw.Background(card, CardColor(i, model.Phase));
            BenchDraw.Label(card, $"Card {i + 1}", Color.white, GameFont.Small, TextAnchor.MiddleCenter);
        }
        info.Calls = Size + 2;
    };
    return scene;
}

string flexKey = null;
BenchScene CreateFlex(AnimatedModel model, bool auto)
{
    var key = $"bench:animated-panel:{Guid.NewGuid():N}";
    flexKey = key;
    var motion = new StaticBehavior<bool> { Target = model.Motion };
    var tween = new TweenBehavior<float>
    {
        Value = auto ? 0f : FixedPhase,
        Target = auto ? 1f : FixedPhase,
        Duration = 2f,
        Easing = Easing.Linear,
    };
    if (auto)
    {
        tween.OnComplete += () =>
        {
            tween.Target = tween.Target > 0.5f ? 0f : 1f;
        };
    }
    tween.Activate();
    var phaseLabel = tween.Select(p => PhaseText(p));
    var cards = new WidgetList();
    for (var i = 0; i < Size; i++)
    {
        var index = i;
        cards.Add(
            new View
            {
                Key = $"card-{i}",
                Width = 110f.Point(),
                Height = 100f.Point(),
                MarginRight = 10f.Point(),
                BackgroundColor = tween.Select(p => CardColor(index, p)),
                Translate = tween.Select(p => new Vector2(0f, CardOffset(p))),
                Children = new WidgetList
                {
                    new Label
                    {
                        Key = $"card-label-{i}",
                        Content = $"Card {i + 1}",
                        Width = 100f.Percent(),
                        Height = 100f.Percent(),
                        TextWrap = false,
                        Font = GameFont.Small,
                        TextAlign = TextAnchor.MiddleCenter,
                        Color = Color.white,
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
                Key = "title",
                Content = "Animated panel",
                Width = 100f.Percent(),
                Height = 24f.Point(),
                TextWrap = false,
                Font = GameFont.Medium,
                TextAlign = TextAnchor.MiddleLeft,
                Color = TextColor,
            },
            new Label
            {
                Key = "phase",
                Content = phaseLabel,
                Width = 100f.Percent(),
                Height = 20f.Point(),
                TextWrap = false,
                Font = GameFont.Small,
                TextAlign = TextAnchor.MiddleLeft,
                Color = MutedColor,
            },
            new View
            {
                Key = "motion-row",
                Width = 100f.Percent(),
                Height = 32f.Point(),
                MarginTop = 8f.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Center,
                Children = new WidgetList
                {
                    new Checkbox
                    {
                        Key = "motion",
                        Checked = motion,
                        OnValueChange = new Action<bool>(value =>
                        {
                            motion.Target = value;
                            model.Motion = value;
                        }),
                    },
                    new Label
                    {
                        Key = "motion-label",
                        Content = "Motion",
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
                Key = "cards",
                Width = 100f.Percent(),
                Height = 140f.Point(),
                MarginTop = 12f.Point(),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Center,
                Children = cards,
            },
        },
    };
    var scene = new BenchScene { Name = "animated-panel-flex", Width = Width, Height = Height };
    var lastFrame = -1;
    scene.OnReady = () =>
    {
        var engine = FVUI.GetEngine(key);
        Assert.NotNull(engine, "animated panel engine missing");
        Assert.Equal(Size * 2 + 7, engine.GetLayoutResults().Count, "animated layout count");
        Bench.AssertRootRect(engine, new Rect(0f, 0f, ContentWidth, ContentHeight), 0.75f, "animated root");
        Bench.AssertRect(engine, "title", new Rect(16f, 16f, 552f, 24f), 0.75f, "animated title");
        Bench.AssertRect(engine, "phase", new Rect(16f, 40f, 552f, 20f), 0.75f, "animated phase");
        Bench.AssertRect(engine, "motion", new Rect(16f, 72f, 24f, 24f), 0.75f, "animated motion");
        Bench.AssertRect(engine, "motion-label", new Rect(48f, 73f, 520f, 22f), 0.75f, "animated motion label");
        Bench.AssertRect(engine, "cards", new Rect(16f, 112f, 552f, 140f), 0.75f, "animated cards row");
        Bench.AssertRect(engine, "card-0", new Rect(16f, 132f, 110f, 100f), 0.75f, "animated first card");
        Bench.AssertRect(engine, "card-label-0", new Rect(16f, 132f, 110f, 100f), 0.75f, "animated first card label");
        Bench.AssertRect(engine, $"card-{Size - 1}", new Rect(376f, 132f, 110f, 100f), 0.75f, "animated last card");
    };
    scene.Render = (rect, info) =>
    {
        if (auto)
        {
            var frame = Time.frameCount;
            if (frame != lastFrame)
            {
                lastFrame = frame;
                tween.Update(StepDelta);
                model.Phase = tween.Value;
            }
        }
        FVUI.Render(key, rect, root);
        var engine = FVUI.GetEngine(key);
        info.DidLayout = engine.DidLayoutCalculationHappenThisCycle;
        info.Calls = Size + 2;
    };
    scene.DisposeAction = () =>
    {
        FVUI.Release(key);
        tween.Reset();
        motion.Reset();
    };
    return scene;
}

var vanillaModel = new AnimatedModel { Phase = FixedPhase, Motion = true };
var vanillaScene = CreateVanilla(vanillaModel, false);
var vanillaHost = await Bench.Open(vanillaScene, "animated-panel-vanilla");
var vanillaInitial = await vanillaHost.Shot("initial");
var vanillaToggle = vanillaHost.PixelPoint(28f, 84f);
await Rwh.Mouse.Click(vanillaToggle.X, vanillaToggle.Y);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(3);
Assert.False(vanillaModel.Motion, "vanilla motion checkbox did not toggle");
var vanillaAfter = await vanillaHost.Shot("paused");
Bench.Close(vanillaHost);

var flexModel = new AnimatedModel { Phase = FixedPhase, Motion = true };
var flexScene = CreateFlex(flexModel, false);
var flexHost = await Bench.Open(flexScene, "animated-panel-flex");
var flexInitial = await flexHost.Shot("initial");
var flexToggle = flexHost.PixelPoint(28f, 84f);
await Rwh.Mouse.Click(flexToggle.X, flexToggle.Y);
await Rwh.Mouse.Move(1, 1);
await Rwh.WaitFrames(3);
Assert.False(flexModel.Motion, "flex motion checkbox did not toggle");
var flexAfter = await flexHost.Shot("paused");
Bench.Close(flexHost);

Assert.Equal(vanillaModel.Motion, flexModel.Motion, "animated model motion equivalence");
Bench.AssertApprox(vanillaModel.Phase, flexModel.Phase, 0.001, "animated model phase equivalence");
Bench.AssertScreenshotsEqual(vanillaInitial, flexInitial, "animated panel initial");
Bench.AssertScreenshotsEqual(vanillaAfter, flexAfter, "animated panel paused");
Bench.Check("animated_panel", Size, "semantic-equivalence", "verified", 4);

await Bench.Measure(
    "animated-panel:4:baseline",
    Scenario,
    "animated_panel",
    "comparison",
    "baseline",
    "vanilla",
    Size,
    Scope,
    () => CreateVanilla(new AnimatedModel { Phase = 0f, Motion = true }, true),
    notes: "4 cards with deterministic linear phase, sin offset, lerp colors and phase label"
);
await Bench.Measure(
    "animated-panel:4:active",
    Scenario,
    "animated_panel",
    "comparison",
    "active",
    "flexverse",
    Size,
    Scope,
    () => CreateFlex(new AnimatedModel { Phase = 0f, Motion = true }, true),
    notes: "4 cards driven by TweenBehavior projections for translate/color and phase label"
);

sealed class AnimatedModel
{
    public float Phase;
    public bool Motion = true;
}
