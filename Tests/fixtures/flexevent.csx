// parents: @.frostline/graph/m-pytest-widgets.xml
#load "../lib/assert.csx"
using FlexVerse;
using FlexVerse.Test.Explorer.Probes;
using UnityEngine;

/// Dispatches FlexEvents along a probe tree the way the engine does.
static class Events
{
    public static WidgetTree Tree(Widget root, Widget child, Widget grandchild)
    {
        var tree = new WidgetTree(new WidgetEngine());
        var parent = tree.CreateInstance(root, null);
        var node = tree.CreateInstance(child, parent);
        tree.CreateInstance(grandchild, node);
        return tree;
    }

    public static Widget Grandchild(WidgetTree tree)
    {
        var child = tree.GetChildInstances(tree.GetRootInstance())[0];
        return tree.GetChildInstances(child)[0];
    }

    public static void MouseDown(WidgetTree tree, Widget target)
    {
        var flexEvent = new FlexEvent(new Event { type = EventType.MouseDown }, target);
        foreach (var widget in tree.TraverseAncestors(target))
        {
            flexEvent.CurrentTarget = widget;
            widget.OnMouseDown(flexEvent);
            if (flexEvent.IsPropagationStopped)
                break;
        }
    }

    public static void Enter(WidgetTree tree, Widget target)
    {
        var flexEvent = new FlexEvent(new Event { type = EventType.MouseMove }, target);
        foreach (var widget in tree.GetAncestorPath(target))
        {
            flexEvent.CurrentTarget = widget;
            widget.OnMouseEnter(flexEvent);
        }
    }

    public static void Leave(WidgetTree tree, Widget target)
    {
        var flexEvent = new FlexEvent(new Event { type = EventType.MouseMove }, target);
        var path = tree.GetAncestorPath(target);
        for (var i = path.Count - 1; i >= 0; i--)
        {
            flexEvent.CurrentTarget = path[i];
            path[i].OnMouseLeave(flexEvent);
        }
    }

    public static void Seen(string fact) =>
        Assert.True(EventProbe.Seen(fact), $"expected probe fact '{fact}' to be recorded");

    public static void NotSeen(string fact) =>
        Assert.False(EventProbe.Seen(fact), $"expected probe fact '{fact}' NOT to be recorded");
}
