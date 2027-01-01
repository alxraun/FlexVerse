<!-- parents: @.frostline/graph/p-flexverse.xml, @.frostline/graph/p-flexverse-tooling.xml -->
# FlexVerse

A declarative reactive framework for RimWorld that includes a UI framework on top of Unity IMGUI.

## Runtime

* `Source/FlexVerse` -> `Behavior` + `FVPAttribute` + `Timeline` + `Widget` + `FVUI`
* `FlexVerseRoot` : `MonoBehaviour` -> `BehaviorRegistry` + `BehaviorUpdater`
* `FlexVerseRoot.Update` -> `BehaviorUpdater.Update` -> `Behavior.Update`
* `Behavior<T>` : `Behavior` -> `Value` + `Target` + `OnActivate` + `OnStart` + `OnUpdate` + `OnComplete` + `OnReset`
* `StaticBehavior<T>` + `TweenBehavior<T>` + `SpringBehavior<T>` + `KeyframeBehavior<T>` + `SequenceBehavior<T>` + `ComputedBehavior<T>` : `Behavior<T>`
* `EffectBehavior` + `TimelineBehavior` : `Behavior`
* `Select` + `Group.Combine` -> `ComputedBehavior`; `Behavior.OnUpdate` -> `ComputedBehavior` + `EffectBehavior`
* `Timeline` -> `ITimelineAction` -> `SequenceAction` | `ParallelAction` | `SetAction` | `CallAction` | `WaitAction` | `WaitUntilAction` | `IfAction` | `WhileAction`
* `SetAction` -> `IPropertyRef.Set` -> `Behavior.OnComplete`
* `Refs` -> `IPropertyRef`; `BindRef` -> `IPropertyRef.Changing`; `WatchRef` -> `IPropertyRef.Changed`
* `ReleaseFvp` -> `BehaviorRegistry.UnregisterSubscriptions` + `ReleaseBehaviors` -> `ReleaseBehavior` -> `BehaviorRegistry.Decrement` => `Behavior.Reset`

## Metaprogramming

* `Source/FlexVerse.SourceGenerators` -> `FlexVerseGenerator` -> `FvpProvider` | `WidgetProvider` -> `FvpEmitter` | `WidgetEmitter`
* `Source/FlexVerse.Weaver` -> `WeaveTask.Execute` -> `AssemblyWeaver.Weave` -> `PropertyWeaver.Execute` -> `_Get{Prop}` + `_Set{Prop}` (standalone Mono.Cecil 0.11.6)
* `FVPAttribute` -> `EnsureFvpInitialized` -> `ActivateBehavior` -> `BehaviorRegistry.Increment` + `Behavior.Activate`
* `_Set{Prop}` -> `SemEquals` -> `Changing` -> `Changed` -> `UnionWith` + `ActivateBehavior` + `ReleaseBehavior`
* `PropAttribute` + `StateAttribute` + `ContextAttribute` : `FVPAttribute`
* `ApplyPropsFromDefinition` -> `PropAttribute`; `InitMembersFromDefinition` -> `PropAttribute` + `StateAttribute`
* `InheritedContextManager` -> `SubscribeConsumer<T>` / `RegisterProvider<T>` + `_Update{Prop}FromAncestor`

## UI

* `FVUI.Render` -> `EngineRegistry.GetOrCreate` -> `WidgetEngine.ProcessUI`
* `WidgetEngine.ProcessUI` -> `FlexEventDispatcher.ProcessEvents` -> `WidgetReconciler` -> `WidgetLayoutCalculator` -> `WidgetGeometryBuilder.Refresh` -> `WidgetRenderer.RenderInstanceTree`
* `Widget.BuildRenderTree` -> `WidgetReconciler` -> `WidgetTree` -> `Widget.Key` + `Widget.OnMount` + `Widget.OnUnmount`
* `WidgetLayoutCalculator` -> `YogaNode.CalculateLayout` + `Widget.MeasureFunc` (`YogaMeasureFunc`) => `Rect`
* `WidgetGeometryBuilder` -> `WidgetGeometrySnapshot` + `Translate` + `Scale` + `Rotate` + `Overflow` + `ZIndex`
* `WidgetGeometrySnapshot` -> `TransformService` + `ClipService` + `WidgetHitTester` + `WidgetRenderer`
* `WidgetHitTester` + `FocusManager` -> `FlexEventDispatcher` -> `FlexEvent` -> `Widget.OnMouseDown` | `Widget.OnKeyDown`
* `WidgetRenderer` -> `Widget.OnGUI` + `Widget.BeginChildrenGUI` + `Widget.EndChildrenGUI` -> `UnityEngine.GUI`
* `View` + `Label` + `Image` + `Button` + `ScrollView` + `CanvasView` + `TextField` + `Checkbox` + `HorizontalSlider` + `AreaSlider` : `Widget`
* `View` + `Image` -> `Widgets/Rendering/Drawers` + `GradientTextures`; `FlexVerseRoot.OnDestroy` -> `AppearanceMasks.DisposeCaches` + `GradientTextures.ClearCache`
* `FVUI.Release` -> `EngineRegistry.Release` -> `WidgetEngine.Shutdown` -> `WidgetTree.RemoveInstance`

## Repository

* `Source/FlexVerse/FlexVerse.csproj` -> `net10.0` + `Verse` + `UnityEngine` (RimWorld 1.7)
* `Source/FlexVerse.Package` -> `build/FlexVerse.targets` + `build/FlexVerse.Weaving.targets` + `tasks/` + `FlexVerse.dll`
* `Source/MSBuild/FlexVerse.Weaving.targets` + `FlexVerse.Debug.targets` -> shared in-process weaving wiring (incremental, design-time skip)
* `Source/Directory.Build.props` + `Source/Directory.Build.targets` -> `Source/MSBuild`
* `Scripts/test.py` -> `uv run pytest` ; offline suite -> `dotnet test`
* `rwh.yaml` -> `rwh run` -> `hooks.beforeRun` -> `dotnet build` -> `Mods/{FlexVerse,FlexVerse.Test}`
* `Source/FlexVerse.Test/Xunit` + `Source/FlexVerse.Test/Explorer` (`Scenarios/`, `Showcases/`, `Probes/`)
* `Tests/conftest.py` -> `pytest_collect_file` -> `test_*.csx` -> `rwh exec --file`
* `Tests/fixtures` + `Tests/lib/assert.csx` + `Source/FlexVerse.Test/Explorer/Probes` -> scenarios
* `Tests/reporting.py` -> `.rwh/runs/<NNNN>/pytest/pytest.log`; `FlexVerse.Log` -> `.rwh/runs/<NNNN>/logs/Player.log`
* `.frostline` -> `p-*.xml` + `s-*.xml` + `ss-*.xml` + `m-*.xml`
