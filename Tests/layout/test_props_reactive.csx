#load "../fixtures/probe_window.csx"
using FlexVerse;
using UnityEngine;

// Layout and visual Props keep their separate effects inside one IMGUI frame.
await ProbeWindow.Run(_ =>
{
    var engine = new WidgetEngine();
    var definition = new View
    {
        Width = 80f.Point(),
        Height = 20f.Point(),
        BorderColor = Color.white,
    };
    var bounds = new Rect(0, 0, 300, 200);
    try
    {
        engine.ProcessUI(definition, bounds);
        var instance = (View)engine.GetRoot();
        Assert.Equal(80f, engine.GetNode(instance).StyleGetWidth().value);
        var tween = new TweenBehavior<Length> { Target = 160f.Point(), Duration = 1f };
        instance.Width = tween;
        tween.Update(0.5f);
        engine.ProcessUI(definition, bounds);
        var width = engine.GetNode(instance).StyleGetWidth().value;
        Assert.True(width > 80f && width < 160f, "Tween OnUpdate did not reach Flexbox");
        instance.BorderColor = Color.red;
        engine.ProcessUI(definition, bounds);
        Assert.False(engine.DidLayoutCalculationHappenThisCycle, "draw-only Prop triggered layout");
        instance.Width = 42f.Point();
        engine.ProcessUI(definition, bounds);
        Assert.Equal(42f, engine.GetNode(instance).StyleGetWidth().value);
        Assert.NotNull(instance.GetProperty("Width"));
    }
    finally
    {
        engine.Shutdown();
    }
});
