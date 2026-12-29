// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../lib/assert.csx"
using System.Runtime.ExceptionServices;
using UnityEngine;
using Verse;

/// A Verse window that runs a check once on its first Repaint frame.
class ProbeWindow : Window
{
    readonly Action<Rect> Check;
    public bool Done;
    public Exception Failure;

    public ProbeWindow(Action<Rect> check)
    {
        Check = check;
        doCloseX = false;
        closeOnAccept = false;
        closeOnCancel = false;
        absorbInputAroundWindow = false;
        optionalTitle = "FlexVerse Probe";
    }

    public override Vector2 InitialSize => new(400f, 300f);

    public override void DoWindowContents(Rect rect)
    {
        if (Done || Event.current.type != EventType.Repaint)
            return;
        try { Check(rect); }
        catch (Exception e) { Failure = e; }
        finally { Done = true; }
    }

    /// Opens the window, waits for the check, rethrows its failure unchanged.
    public static async Task Run(Action<Rect> check, int maxFrames = 90)
    {
        var window = new ProbeWindow(check);
        Find.WindowStack.Add(window);
        try
        {
            for (var frame = 0; frame < maxFrames && !window.Done; frame++)
                await Rwh.WaitFrames(1);
            Assert.True(window.Done, "probe window never rendered a frame");
            if (window.Failure != null)
                ExceptionDispatchInfo.Capture(window.Failure).Throw();
        }
        finally
        {
            Find.WindowStack.TryRemove(window, doCloseSound: false);
        }
    }
}
