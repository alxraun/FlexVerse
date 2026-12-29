#load "../../fixtures/probe_window.csx"
using FlexTools;
using FlexTools.WidgetInspector;
using FlexTools.WidgetInspector.Inspection;
using FlexTools.WidgetInspector.Models;
using FlexTools.WidgetInspector.Overlays;
using FlexTools.WidgetInspector.Tracking;
using FlexTools.WidgetInspector.Widgets;
using FlexVerse;
using FlexVerse.Test.Explorer.Probes;
using Inspector = FlexTools.WidgetInspector.Inspection.WidgetInspector;

var uiKey = "FlexTools.WidgetInspector.Inspector";

DebugPropertyNode Prop(DebugNode node, string name) => node.Properties.Single(p => p.Name == name);

IEnumerable<Widget> Descendants(WidgetEngine engine, Widget widget)
{
    yield return widget;
    foreach (var child in engine.GetChildren(widget))
    foreach (var descendant in Descendants(engine, child))
        yield return descendant;
}

void CheckUi(DebugNode snapshot, DebugNode updatedSnapshot, Rect rect)
{
    var ui = EngineRegistry.GetOrCreate(uiKey);
    var definition = new InspectorApp
    {
        RootNode = snapshot,
        EngineKeys = new[] { "inspector-pytest" },
        EngineKey = "inspector-pytest",
        Settings = new InspectorSettings(),
        ShowBoxModel = true,
        ShowHeatmap = true,
        HeatDecayDuration = 0.5f,
        ActiveFilters = new HashSet<string> { "State" },
    };
    try
    {
        for (var i = 0; i < 4; i++)
            ui.ProcessUI(definition, rect);
        var labels = Descendants(ui, ui.GetRoot()).OfType<Label>().Select(l => l.Content.Value).ToArray();
        Assert.True(labels.Contains("STRUCTURE") && labels.Contains("PREFERENCES"), "tab labels were not copied into UI instances");
        var hierarchy = Descendants(ui, ui.GetRoot()).OfType<HierarchyTree>().Single();
        var nodeId = snapshot.InstanceID;
        var rowButton = Descendants(ui, hierarchy).OfType<Button>()
            .Single(b => b.Label.Value?.Contains(snapshot.TypeName) == true);
        rowButton.OnMouseUp(new FlexEvent(new Event { type = EventType.MouseUp, button = 0 }, rowButton));
        for (var i = 0; i < 4; i++)
            ui.ProcessUI(definition, rect);
        var propertyRow = Descendants(ui, ui.GetRoot()).OfType<PropertyRow>()
            .Single(r => r.Property.Value.Name == "Counter");
        var propertyButton = Descendants(ui, propertyRow).OfType<Button>().Single();
        propertyButton.OnMouseUp(new FlexEvent(new Event { type = EventType.MouseUp, button = 0 }, propertyButton));
        for (var i = 0; i < 4; i++)
            ui.ProcessUI(definition, rect);
        Assert.True(Descendants(ui, propertyRow).OfType<BehaviorItem>().Any(), "behavior details did not open");
        definition = (InspectorApp)definition.Clone();
        definition.RootNode = updatedSnapshot;
        for (var i = 0; i < 5; i++)
            ui.ProcessUI(definition, rect);
        Assert.Equal("8", propertyRow.Property.Value.ValueDisplay);
        Assert.True(propertyRow.IsOpen.Value, "snapshot refresh reset drawer state");
        hierarchy.ShowMembersNodeIds = new HashSet<int>();
        hierarchy.CollapsedNodeIds = new HashSet<int> { nodeId };
        for (var i = 0; i < 4; i++)
            ui.ProcessUI(definition, rect);
        Assert.False(Descendants(ui, ui.GetRoot()).OfType<PropertyRow>().Any(), "closed member rows survived reconciliation");
        ((InspectorApp)ui.GetRoot()).ActiveTab = 1;
        for (var i = 0; i < 4; i++)
            ui.ProcessUI(definition, rect);
        labels = Descendants(ui, ui.GetRoot()).OfType<Label>().Select(l => l.Content.Value).ToArray();
        Assert.True(labels.Contains("DEBUG OVERLAYS"), "active tab did not reconcile preferences");
        Assert.Equal(6, Descendants(ui, ui.GetRoot()).OfType<Checkbox>().Count());
        definition = (InspectorApp)definition.Clone();
        definition.ShowHeatmap = false;
        definition.HeatDecayDuration = 1.25f;
        for (var i = 0; i < 5; i++)
            ui.ProcessUI(definition, rect);
        var slider = Descendants(ui, ui.GetRoot()).OfType<HorizontalSlider>().Single();
        Assert.True(slider.Disabled.Value && Math.Abs(slider.Value.Value - 1.25f) < 0.001f,
            "preferences failed to update the native slider's controlled Props");
    }
    finally
    {
        FVUI.Release(uiKey);
    }
}

// Inspection preserves the live FlexVerse API: targets stay untouched,
// snapshots are immutable, observation follows rebinding and stops on dispose.

// The F12 hotkey is a no-op while the tool is disabled in the host's stored
// settings; the scenario owns its enable state instead of the machine's.
if (FlexTools.ToolManager.GetTool<FlexTools.WidgetInspector.WidgetInspector>() == null)
{
    FlexTools.FlexToolsMod.Settings.SetToolEnabled("WidgetInspector", true);
    FlexTools.ToolManager.RefreshTool("WidgetInspector", true);
}

await ProbeWindow.Run(rect =>
{
    var tracker = new ChangeTracker();
    var inspector = new Inspector(tracker);
    var engine = new WidgetEngine("inspector-pytest");
    var definition = new InspectorProbeRoot { Width = 220f.Point(), Height = 100f.Point() };
    try
    {
        engine.ProcessUI(definition, rect);
        var root = (InspectorProbeRoot)engine.GetRoot();
        Assert.True(root.Children.Value.Count == 0, "probe must have no declarative Children");
        var first = inspector.Inspect(engine);
        engine.ProcessUI(definition, rect);
        Assert.False(engine.DidLayoutCalculationHappenThisCycle, "inspection forced an extra layout pass");
        var child = first.Children.Single();
        Assert.True(object.ReferenceEquals(child.GetTarget(), engine.GetChildren(root).Single()),
            "debugger did not inspect the live generated child instance");
        Assert.Equal("2.5", Prop(first, "Speed").ValueDisplay);
        Assert.Equal("State", Prop(first, "Counter").Kind);
        Assert.Equal("FVP", Prop(first, "Baseline").Kind);
        Assert.Equal("Prop", Prop(first, "Width").Kind);
        Assert.False(first.Properties.Any(p => p.Name == "Unannotated"), "unannotated member entered inspection");
        Assert.Equal("3", Prop(first, "InheritedSpeed").ValueDisplay);
        var behavior = Prop(first, "Speed").BehaviorNode;
        Assert.Equal("Active", behavior.Parameters["State"]);
        Assert.Equal("False", behavior.Parameters["IsUpdating"]);
        Assert.Null(behavior.RefCount);

        tracker.Clear();
        root.Counter = 7f;
        Assert.True(tracker.GetHeat(root, 0.5f) > 0.9f, "slot replacement was not tracked");
        tracker.Clear();
        root.Counter.Target = 8f;
        Assert.True(tracker.GetHeat(root, 0.5f) > 0.9f, "WatchRef missed an update after rebinding");
        Assert.Equal(0f, tracker.GetHeat(root, 0f));
        var second = inspector.Inspect(engine);
        Assert.Equal(first.InstanceID, second.InstanceID);
        Assert.Equal("1", Prop(first, "Counter").ValueDisplay);
        Assert.Equal("8", Prop(second, "Counter").ValueDisplay);

        var originalMatrix = GUI.matrix;
        new BoxModelOverlay().Draw(engine, root);
        Assert.True(GUI.matrix == originalMatrix, "overlay leaked GUI.matrix");
        var isolated = new WidgetEngine(uiKey);
        try
        {
            isolated.ProcessUI(new View(), rect);
            Assert.Null(inspector.Inspect(isolated));
        }
        finally
        {
            isolated.Shutdown();
        }

        var staleSignalRan = false;
        root.ShowChild = false;
        engine.Post(new SignalInfo(engine.GetChildren(root).Single(), () => staleSignalRan = true));
        engine.ProcessUI(definition, rect);
        Assert.True(!staleSignalRan && engine.GetChildren(root).Count == 0,
            "a queued signal ran after its source was removed earlier in the same pass");

        CheckUi(first, second, rect);
        inspector.Dispose();
        tracker.Clear();
        root.Counter.Target = 9f;
        Assert.Equal(0f, tracker.GetHeat(root, 0.5f));
        engine.Shutdown();
        Assert.Null(inspector.Inspect(engine));
    }
    finally
    {
        inspector.Dispose();
        engine.Shutdown();
    }
});

// The real F12 hotkey opens the inspector window with its FVUI engine and closes both.
await Rwh.Keyboard.Press(KeyCode.F12);
await Rwh.WaitFrames(3);
Assert.True(Find.WindowStack.Windows.OfType<InspectorWindow>().Any(), "F12 did not open the debugger window");
Assert.True(EngineRegistry.Contains(uiKey), "the debugger window did not create its FVUI engine");
await Rwh.Keyboard.Press(KeyCode.F12);
await Rwh.WaitFrames(3);
Assert.False(Find.WindowStack.Windows.OfType<InspectorWindow>().Any(), "F12 did not close the debugger window");
Assert.False(EngineRegistry.Contains(uiKey), "closing through F12 leaked the debugger engine");
