// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../lib/assert.csx"
using FlexVerse;
using FlexVerse.Test.Explorer.Probes;
using UnityEngine;
using Verse;

/// Drives the compiled FocusProbeWindow (Source/FlexVerse.Test/Explorer/Probes).
static class Focus
{
    public static FocusProbeWindow Window;

    /// Opens the probe and waits until it rendered a frame nothing else absorbs.
    public static async Task Open()
    {
        // Startup dialogs (Steam API without Steam) absorb input around themselves.
        Find.WindowStack.TryRemoveAssignableFromType(typeof(Dialog_MessageBox), doCloseSound: false);
        FocusProbe.Clear();
        Close();
        Window = new FocusProbeWindow();
        Find.WindowStack.Add(Window);
        for (var i = 0; i < 30 && !FocusProbe.Seen("gui:frame"); i++)
            await Rwh.WaitFrames(2);
        Assert.True(FocusProbe.Seen("gui:frame"), "focus probe window never rendered a frame");
        Assert.True(Find.WindowStack.GetsInput(null), "another open window absorbs input around itself");
    }

    /// Arms a programmatic mouse down on the text field; the window delivers it next Repaint.
    public static async Task Click()
    {
        FocusProbe.ProgrammaticFocusArmed = true;
        for (var i = 0; i < 30 && !FocusProbe.Seen("click:emulated"); i++)
            await Rwh.WaitFrames(2);
        Assert.True(FocusProbe.Seen("click:emulated"), "programmatic click never reached the text field");
    }

    /// Arms a synthetic key down delivered through FVUI next Repaint.
    public static async Task Press(KeyCode key)
    {
        FocusProbe.ProgrammaticKeyArmed = key;
        var expected = $"key:injected:{key}";
        for (var i = 0; i < 30 && !FocusProbe.Seen(expected); i++)
            await Rwh.WaitFrames(2);
        Assert.True(FocusProbe.Seen(expected), $"synthetic key {key} was never injected through FVUI");
    }

    public static void Seen(string fact) =>
        Assert.True(FocusProbe.Seen(fact), $"expected focus fact '{fact}' recorded");

    public static void NotSeen(string fact) =>
        Assert.False(FocusProbe.Seen(fact), $"expected focus fact '{fact}' NOT recorded");

    public static void StillOpen() =>
        Assert.True(Find.WindowStack.IsOpen(Window), "expected the focus probe window to stay open");

    public static void Close()
    {
        if (Window != null && Find.WindowStack.IsOpen(Window))
            Find.WindowStack.TryRemove(Window, doCloseSound: false);
        Window = null;
        FocusProbeWindow.ReleaseEngine();
    }
}
