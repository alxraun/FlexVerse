// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Collections.Immutable;
using System.Linq;
using FlexVerse.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace FlexVerse.Test.SourceGenerators
{
    /// <summary>
    /// xunit coverage for the source-generator semantics documented by the
    /// legacy screen fixtures Source/FlexVerse.Test/Explorer/System/
    /// SgLifecycleMethodsTest.cs, SgPropertyGenericReactivityFlagTest.cs and
    /// SgPropertyNonGenericReactivityFlagTest.cs (namespace
    /// FlexVerse.Test.Explorer (legacy fixtures)). Those classes stay as compile-time
    /// documentation fixtures; these tests run FlexVerseGenerator in-process
    /// over the same property shapes:
    /// [Prop]/[State]/[Context] on Behavior/int,
    /// TweenBehavior/int (generic concrete), Behavior (non-generic
    /// abstract) and EffectBehavior (non-generic concrete), plus the
    /// ReconcileOnSet/ReconcileOnUpdate/MarkDirtyOnSet/MarkDirtyOnUpdate
    /// reactivity flags.
    ///
    /// Oracle substrates follow GeneratorsFlexVerseGeneratorTests: WidgetEmitter
    /// writes every member with a deterministic CodeBuilder layout, so the
    /// substrings below are the stable output contract.
    /// </summary>
    public class WidgetEmitterSemanticsTests
    {
        private const string LifecycleFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class SampleWidget : Widget
                {
                    [Prop] private Behavior<int> GenericAbstractProp { get; set; }
                    [Prop] private TweenBehavior<int> GenericConcreteProp { get; set; }
                    [Prop] private Behavior NonGenericAbstractProp { get; set; }
                    [Prop] private EffectBehavior NonGenericConcreteProp { get; set; }

                    [State] private Behavior<int> GenericAbstractState { get; set; }
                    [State] private TweenBehavior<int> GenericConcreteState { get; set; }
                    [State] private Behavior NonGenericAbstractState { get; set; }
                    [State] private EffectBehavior NonGenericConcreteState { get; set; }

                    [Context] private Behavior<int> GenericAbstractInheritedContextProvider { get; set; } = 1;
                    [Context] private TweenBehavior<int> GenericConcreteInheritedContextProvider { get; set; } =
                        Animate.State(1);
                    [Context] private Behavior NonGenericAbstractInheritedContextProvider { get; set; } =
                        Effect.Create();
                    [Context] private EffectBehavior NonGenericConcreteInheritedContextProvider { get; set; } =
                        Effect.Create();

                    [Context] private Behavior<int> GenericAbstractInheritedContextConsumer { get; set; }
                    [Context] private Behavior<int> GenericConcreteInheritedContextConsumer { get; set; }
                    [Context] private Behavior NonGenericAbstractInheritedContextConsumer { get; set; }
                    [Context] private Behavior NonGenericConcreteInheritedContextConsumer { get; set; }
                }
            }
            """;

        private const string GenericReactivityFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class SampleWidget : Widget
                {
                    [State(ReconcileOnSet = true)] private Behavior<int> AbstractReconcileOnSetState { get; set; }
                    [State(ReconcileOnUpdate = true)] private Behavior<int> AbstractReconcileOnUpdateState { get; set; }
                    [State(MarkDirtyOnSet = true)] private Behavior<int> AbstractMarkDirtyOnSetState { get; set; }
                    [State(MarkDirtyOnUpdate = true)] private Behavior<int> AbstractMarkDirtyOnUpdateState { get; set; }

                    [Prop(ReconcileOnSet = true)] private Behavior<int> AbstractReconcileOnSetProp { get; set; }
                    [Prop(ReconcileOnUpdate = true)] private Behavior<int> AbstractReconcileOnUpdateProp { get; set; }
                    [Prop(MarkDirtyOnSet = true)] private Behavior<int> AbstractMarkDirtyOnSetProp { get; set; }
                    [Prop(MarkDirtyOnUpdate = true)] private Behavior<int> AbstractMarkDirtyOnUpdateProp { get; set; }

                    [Context(ReconcileOnSet = true)] private Behavior<int> AbstractReconcileOnSetInheritedContext { get; set; }
                    [Context(ReconcileOnUpdate = true)] private Behavior<int> AbstractReconcileOnUpdateInheritedContext { get; set; }
                    [Context(MarkDirtyOnSet = true)] private Behavior<int> AbstractMarkDirtyOnSetInheritedContext { get; set; }
                    [Context(MarkDirtyOnUpdate = true)] private Behavior<int> AbstractMarkDirtyOnUpdateInheritedContext { get; set; }

                    [State(ReconcileOnSet = true)] private TweenBehavior<int> ConcreteReconcileOnSetState { get; set; }
                    [State(ReconcileOnUpdate = true)] private TweenBehavior<int> ConcreteReconcileOnUpdateState { get; set; }
                    [State(MarkDirtyOnSet = true)] private TweenBehavior<int> ConcreteMarkDirtyOnSetState { get; set; }
                    [State(MarkDirtyOnUpdate = true)] private TweenBehavior<int> ConcreteMarkDirtyOnUpdateState { get; set; }

                    [Prop(ReconcileOnSet = true)] private TweenBehavior<int> ConcreteReconcileOnSetProp { get; set; }
                    [Prop(ReconcileOnUpdate = true)] private TweenBehavior<int> ConcreteReconcileOnUpdateProp { get; set; }
                    [Prop(MarkDirtyOnSet = true)] private TweenBehavior<int> ConcreteMarkDirtyOnSetProp { get; set; }
                    [Prop(MarkDirtyOnUpdate = true)] private TweenBehavior<int> ConcreteMarkDirtyOnUpdateProp { get; set; }

                    [Context(ReconcileOnSet = true)] private TweenBehavior<int> ConcreteReconcileOnSetInheritedContext { get; set; } = Animate.State(1);
                    [Context(ReconcileOnUpdate = true)] private TweenBehavior<int> ConcreteReconcileOnUpdateInheritedContext { get; set; } = Animate.State(1);
                    [Context(MarkDirtyOnSet = true)] private TweenBehavior<int> ConcreteMarkDirtyOnSetInheritedContext { get; set; } = Animate.State(1);
                    [Context(MarkDirtyOnUpdate = true)] private TweenBehavior<int> ConcreteMarkDirtyOnUpdateInheritedContext { get; set; } = Animate.State(1);
                }
            }
            """;

        private const string NonGenericReactivityFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class SampleWidget : Widget
                {
                    [State(ReconcileOnSet = true)] private Behavior AbstractReconcileOnSetState { get; set; }
                    [State(MarkDirtyOnSet = true)] private Behavior AbstractMarkDirtyOnSetState { get; set; }

                    [Prop(ReconcileOnSet = true)] private Behavior AbstractReconcileOnSetProp { get; set; }
                    [Prop(MarkDirtyOnSet = true)] private Behavior AbstractMarkDirtyOnSetProp { get; set; }

                    [Context(ReconcileOnSet = true)] private Behavior AbstractReconcileOnSetInheritedContext { get; set; }
                    [Context(MarkDirtyOnSet = true)] private Behavior AbstractMarkDirtyOnSetInheritedContext { get; set; }

                    [State(ReconcileOnSet = true)] private EffectBehavior ConcreteReconcileOnSetState { get; set; }
                    [State(MarkDirtyOnSet = true)] private EffectBehavior ConcreteMarkDirtyOnSetState { get; set; }

                    [Prop(ReconcileOnSet = true)] private EffectBehavior ConcreteReconcileOnSetProp { get; set; }
                    [Prop(MarkDirtyOnSet = true)] private EffectBehavior ConcreteMarkDirtyOnSetProp { get; set; }

                    [Context(ReconcileOnSet = true)] private EffectBehavior ConcreteReconcileOnSetInheritedContext { get; set; } = Effect.Create();
                    [Context(MarkDirtyOnSet = true)] private EffectBehavior ConcreteMarkDirtyOnSetInheritedContext { get; set; } = Effect.Create();
                }
            }
            """;

        private const string DefaultFlagsFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class SampleWidget : Widget
                {
                    [Prop] private Behavior<int> PlainProp { get; set; }
                    [State] private Behavior<int> PlainState { get; set; }
                }
            }
            """;

        private const string ExplicitInitializerFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class SampleWidget : Widget
                {
                    private static readonly bool Flag = true;

                    [State] private TimelineBehavior Playback { get; set; } =
                        Timeline.Create(Timeline.Wait(1f));
                    [Prop] private Behavior<int> Count { get; set; } = 0;
                    [Prop] private TweenBehavior<int> Tween { get; set; } = Animate.State(1);
                    [Prop] private EffectBehavior ReactionEffect { get; set; } =
                        FlexVerse.Effect.Create();
                    [Prop] private Behavior Conditional { get; set; } =
                        Flag ? FlexVerse.Effect.Create() : NullBehavior.Instance;

                    [Prop] private Behavior<int> UninitializedTyped { get; set; }
                    [Prop] private Behavior UninitializedUntyped { get; set; }
                    [Prop] private TweenBehavior<int> UninitializedTween { get; set; }
                    [Prop] private EffectBehavior UninitializedEffect { get; set; }
                    [Prop] private Behavior<int> NullInitialized { get; set; } = null;
                    [Prop] private Behavior<int> DefaultInitialized { get; set; } = default;
                }
            }
            """;

        private const string UninitializedTimelineFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class SampleWidget : Widget
                {
                    [State] private TimelineBehavior Playback { get; set; }
                }
            }
            """;

        private static List<Diagnostic> Errors(ImmutableArray<Diagnostic> diagnostics) =>
            diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToList();

        private static void AssertNoErrors(ImmutableArray<Diagnostic> diagnostics)
        {
            var errors = Errors(diagnostics);
            Assert.True(
                errors.Count == 0,
                "Expected zero compilation errors, got:\n"
                    + string.Join("\n", errors.Select(d => $"{d.Id}: {d.GetMessage()}"))
            );
        }

        [Fact]
        public void AllLifecyclePropertyShapes_CompilesWithoutErrors_AfterGeneration()
        {
            var (diagnostics, _) = GeneratorRunner.Run(LifecycleFixture);
            AssertNoErrors(diagnostics);
        }

        [Fact]
        public void ExplicitInitializerShapes_CompilesWithoutErrors_AfterGeneration()
        {
            var (diagnostics, _) = GeneratorRunner.Run(ExplicitInitializerFixture);
            AssertNoErrors(diagnostics);
        }

        [Fact]
        public void GenericReactivityPropertyShapes_CompilesWithoutErrors_AfterGeneration()
        {
            var (diagnostics, _) = GeneratorRunner.Run(GenericReactivityFixture);
            AssertNoErrors(diagnostics);
        }

        [Fact]
        public void NonGenericReactivityPropertyShapes_CompilesWithoutErrors_AfterGeneration()
        {
            var (diagnostics, _) = GeneratorRunner.Run(NonGenericReactivityFixture);
            AssertNoErrors(diagnostics);
        }

        [Fact]
        public void PropAndStateShapes_EmitTypedBackingFieldChangingAndChanged_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            (string camel, string pascal, string type)[] shapes =
            [
                ("genericAbstractProp", "GenericAbstractProp", "Behavior<int>"),
                ("genericConcreteProp", "GenericConcreteProp", "TweenBehavior<int>"),
                ("nonGenericAbstractProp", "NonGenericAbstractProp", "Behavior"),
                ("nonGenericConcreteProp", "NonGenericConcreteProp", "EffectBehavior"),
                ("genericAbstractState", "GenericAbstractState", "Behavior<int>"),
                ("genericConcreteState", "GenericConcreteState", "TweenBehavior<int>"),
                ("nonGenericAbstractState", "NonGenericAbstractState", "Behavior"),
                ("nonGenericConcreteState", "NonGenericConcreteState", "EffectBehavior"),
            ];

            var propRegion = Region(generated, "Prop");
            var stateRegion = Region(generated, "State");
            foreach (var (camel, pascal, type) in shapes)
            {
                var region = camel.EndsWith("Prop") ? propRegion : stateRegion;
                Assert.Contains($"protected Action _{camel}Changing;", region);
                Assert.Contains($"protected Action _{camel}Changed;", region);
                Assert.Contains($"protected {type} _{camel};", region);
                Assert.Contains($"protected {type} _{pascal}", region);
            }
        }

        [Fact]
        public void PropAndStateSetters_SynchronizeAcrossLifecycleWithBehaviorActivation_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            Assert.Contains("#region Prop", generated);
            Assert.Contains("#region State", generated);
            Assert.Contains("switch (this.LifecycleState)", generated);
            Assert.Contains("case Widget.Lifecycle.Definition:", generated);
            Assert.Contains("case Widget.Lifecycle.Instance:", generated);
            Assert.Contains("@old.SemEquals(@new) == true) return;", generated);
            Assert.Contains("this.ActivateBehavior(@new);", generated);
            Assert.Contains("this.ReleaseBehavior(@old);", generated);
        }

        [Fact]
        public void InitMembersFromDefinition_UsesShapeSpecificBehaviorDefaults_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            var initRegion = Region(generated, "InitMembersFromDefinition");
            Assert.Contains(
                "this.GenericAbstractProp = def.GenericAbstractProp ?? new FlexVerse.StaticBehavior<int>();",
                initRegion
            );
            Assert.Contains(
                "this.GenericConcreteProp = def.GenericConcreteProp ?? new TweenBehavior<int>();",
                initRegion
            );
            Assert.Contains(
                "this.NonGenericAbstractProp = def.NonGenericAbstractProp ?? FlexVerse.NullBehavior.Instance;",
                initRegion
            );
            Assert.Contains(
                "this.NonGenericConcreteProp = def.NonGenericConcreteProp ?? new EffectBehavior();",
                initRegion
            );
            Assert.Contains(
                "this.GenericAbstractState = def.GenericAbstractState ?? new FlexVerse.StaticBehavior<int>();",
                initRegion
            );
            Assert.Contains(
                "this.GenericConcreteState = def.GenericConcreteState ?? new TweenBehavior<int>();",
                initRegion
            );
            Assert.Contains(
                "this.NonGenericAbstractState = def.NonGenericAbstractState ?? FlexVerse.NullBehavior.Instance;",
                initRegion
            );
            Assert.Contains(
                "this.NonGenericConcreteState = def.NonGenericConcreteState ?? new EffectBehavior();",
                initRegion
            );
        }

        [Fact]
        public void InitMembersFromDefinition_UsesTypedInitializerFallbackAndPreservesDefaults_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(ExplicitInitializerFixture);

            var initRegion = Region(generated, "InitMembersFromDefinition");
            Assert.Contains(
                "this.Playback = def.Playback ?? (TimelineBehavior)(Timeline.Create(Timeline.Wait(1f)));",
                initRegion
            );
            Assert.DoesNotContain("new TimelineBehavior()", initRegion);
            Assert.Contains("this.Count = def.Count ?? (Behavior<int>)(0);", initRegion);
            Assert.Contains(
                "this.Tween = def.Tween ?? (TweenBehavior<int>)(Animate.State(1));",
                initRegion
            );
            Assert.Contains(
                "this.ReactionEffect = def.ReactionEffect ?? (EffectBehavior)(FlexVerse.Effect.Create());",
                initRegion
            );
            Assert.Contains(
                "this.Conditional = def.Conditional ?? (Behavior)(Flag ? FlexVerse.Effect.Create() : NullBehavior.Instance);",
                initRegion
            );

            Assert.Contains(
                "this.UninitializedTyped = def.UninitializedTyped ?? new FlexVerse.StaticBehavior<int>();",
                initRegion
            );
            Assert.Contains(
                "this.UninitializedUntyped = def.UninitializedUntyped ?? FlexVerse.NullBehavior.Instance;",
                initRegion
            );
            Assert.Contains(
                "this.UninitializedTween = def.UninitializedTween ?? new TweenBehavior<int>();",
                initRegion
            );
            Assert.Contains(
                "this.UninitializedEffect = def.UninitializedEffect ?? new EffectBehavior();",
                initRegion
            );
            Assert.Contains(
                "this.NullInitialized = def.NullInitialized ?? new FlexVerse.StaticBehavior<int>();",
                initRegion
            );
            Assert.Contains(
                "this.DefaultInitialized = def.DefaultInitialized ?? new FlexVerse.StaticBehavior<int>();",
                initRegion
            );
        }

        [Fact]
        public void TimelineBehaviorWithoutInitializer_LeavesConstructorErrorToCSharp()
        {
            var (diagnostics, generated) = GeneratorRunner.Run(UninitializedTimelineFixture);

            var initRegion = Region(generated, "InitMembersFromDefinition");
            Assert.Contains(
                "this.Playback = def.Playback ?? new TimelineBehavior();",
                initRegion
            );

            var errors = Errors(diagnostics);
            Assert.NotEmpty(errors);
            Assert.DoesNotContain(
                errors,
                d => d.Id.StartsWith("FV", StringComparison.Ordinal)
            );
            Assert.Contains(errors, d => d.Id.StartsWith("CS", StringComparison.Ordinal));
        }

        [Fact]
        public void ApplyPropsFromDefinition_AppliesPropsOnly_NotStates_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            var applyRegion = Region(generated, "ApplyPropsFromDefinition");
            Assert.Contains("this.GenericAbstractProp = genericAbstractPropBehavior;", applyRegion);
            Assert.Contains(
                "this.NonGenericConcreteProp = nonGenericConcretePropBehavior;",
                applyRegion
            );
            Assert.DoesNotContain("GenericAbstractState", applyRegion);
            Assert.DoesNotContain("NonGenericConcreteState", applyRegion);
        }

        [Fact]
        public void CloneMembersFromDefinition_ClonesWithExactPropertyType_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            var cloneRegion = Region(generated, "CloneMembersFromDefinition");
            Assert.Contains("CloneUntyped() as Behavior<int>;", cloneRegion);
            Assert.Contains("CloneUntyped() as TweenBehavior<int>;", cloneRegion);
            Assert.Contains("CloneUntyped() as Behavior;", cloneRegion);
            Assert.Contains("CloneUntyped() as EffectBehavior;", cloneRegion);
        }

        [Fact]
        public void ReleaseBehaviors_ReleasesPropsAndStates_ButNotInheritedContext_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            var releaseRegion = Region(generated, "ReleaseBehaviors");
            Assert.Contains(
                "var oldGenericAbstractProp = this._genericAbstractProp;",
                releaseRegion
            );
            Assert.Contains("this.ReleaseBehavior(oldGenericAbstractProp);", releaseRegion);
            Assert.Contains(
                "var oldNonGenericConcreteState = this._nonGenericConcreteState;",
                releaseRegion
            );
            Assert.Contains("this.ReleaseBehavior(oldNonGenericConcreteState);", releaseRegion);
            Assert.DoesNotContain("InheritedContext", releaseRegion);
        }

        [Fact]
        public void InheritedContextProvider_RegistersProviderAndPreservesFieldInitializer_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            var contextRegion = Region(generated, "InheritedContext");
            Assert.Contains(
                "protected Behavior<int> _genericAbstractInheritedContextProvider = 1;",
                contextRegion
            );
            Assert.Contains(
                "this.Engine.InheritedContextManager.RegisterProvider<int>(this, nameof(GenericAbstractInheritedContextProvider), @new);",
                contextRegion
            );
            Assert.Contains(
                "protected void _UpdateGenericAbstractInheritedContextProviderFromAncestor(Behavior<int> value)",
                contextRegion
            );
            Assert.Contains(
                "TweenBehavior<int> _genericConcreteInheritedContextProvider",
                contextRegion
            );
            Assert.Contains(
                "EffectBehavior _nonGenericConcreteInheritedContextProvider",
                contextRegion
            );

            var deinitRegion = Region(generated, "DeinitInheritedContext");
            Assert.Contains(
                "this.Engine.InheritedContextManager.ReleaseInheritedContext<int>(this, nameof(GenericAbstractInheritedContextProvider));",
                deinitRegion
            );
        }

        [Fact]
        public void InheritedContextConsumer_SubscribesWithoutRegistering_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(LifecycleFixture);

            var initRegion = Region(generated, "InitInheritedContext");
            Assert.Contains(
                "this.Engine.InheritedContextManager.SubscribeConsumer<int>(this, nameof(GenericAbstractInheritedContextConsumer), _UpdateGenericAbstractInheritedContextConsumerFromAncestor);",
                initRegion
            );

            var contextRegion = Region(generated, "InheritedContext");
            Assert.Contains(
                "protected void _UpdateGenericAbstractInheritedContextConsumerFromAncestor(Behavior<int> value)",
                contextRegion
            );

            Assert.Contains(
                "InheritedContextManager.RegisterProvider<int>(this, nameof(GenericAbstractInheritedContextConsumer), @new);",
                contextRegion
            );
        }

        [Fact]
        public void GenericReactivityFlags_WireReconcileAndMarkDirtySignals_Oracle()
        {
            var (diagnostics, generated) = GeneratorRunner.Run(GenericReactivityFixture);
            AssertNoErrors(diagnostics);

            var reconciledSet = SetterOf(generated, "_AbstractReconcileOnSetProp");
            Assert.Contains("System.Action onSetAction = () =>", reconciledSet);
            Assert.Contains("this.Engine.ReconcileChildren(this);", reconciledSet);
            Assert.DoesNotContain("MarkNodeAsDirty", reconciledSet);
            Assert.Contains("this.Engine.Post(new SignalInfo(this, onSetAction));", reconciledSet);

            var reconciledUpdate = SetterOf(generated, "_AbstractReconcileOnUpdateProp");
            Assert.Contains(
                "@new.OnUpdate += (_) => this.Engine.Post(new SignalInfo(this, onUpdateAction));",
                reconciledUpdate
            );
            Assert.Contains("this.Engine.ReconcileChildren(this);", reconciledUpdate);
            Assert.DoesNotContain("onSetAction", reconciledUpdate);

            var dirtySet = SetterOf(generated, "_AbstractMarkDirtyOnSetProp");
            Assert.Contains("System.Action onSetAction = () =>", dirtySet);
            Assert.Contains("this.Engine.MarkNodeAsDirty(this);", dirtySet);
            Assert.DoesNotContain("ReconcileChildren", dirtySet);

            var dirtyUpdate = SetterOf(generated, "_AbstractMarkDirtyOnUpdateProp");
            Assert.Contains(
                "@new.OnUpdate += (_) => this.Engine.Post(new SignalInfo(this, onUpdateAction));",
                dirtyUpdate
            );
            Assert.Contains("this.Engine.MarkNodeAsDirty(this);", dirtyUpdate);
            Assert.DoesNotContain("ReconcileChildren", dirtyUpdate);

            Assert.Contains(
                "this.Engine.ReconcileChildren(this);",
                SetterOf(generated, "_ConcreteReconcileOnSetState")
            );
            Assert.Contains(
                "this.Engine.MarkNodeAsDirty(this);",
                SetterOf(generated, "_ConcreteMarkDirtyOnSetState")
            );
            Assert.Contains(
                "this.Engine.ReconcileChildren(this);",
                SetterOf(generated, "_AbstractReconcileOnSetInheritedContext")
            );
            Assert.Contains(
                "this.Engine.MarkNodeAsDirty(this);",
                SetterOf(generated, "_AbstractMarkDirtyOnSetInheritedContext")
            );
        }

        [Fact]
        public void NonGenericReactivityFlags_WireReconcileAndMarkDirtySignals_Oracle()
        {
            var (diagnostics, generated) = GeneratorRunner.Run(NonGenericReactivityFixture);
            AssertNoErrors(diagnostics);

            foreach (
                var property in new[]
                {
                    "_AbstractReconcileOnSetProp",
                    "_AbstractReconcileOnSetInheritedContext",
                    "_ConcreteReconcileOnSetProp",
                    "_ConcreteReconcileOnSetState",
                    "_ConcreteReconcileOnSetInheritedContext",
                }
            )
            {
                var setter = SetterOf(generated, property);
                Assert.Contains("System.Action onSetAction = () =>", setter);
                Assert.Contains("this.Engine.ReconcileChildren(this);", setter);
            }

            foreach (
                var property in new[]
                {
                    "_AbstractMarkDirtyOnSetProp",
                    "_AbstractMarkDirtyOnSetState",
                    "_AbstractMarkDirtyOnSetInheritedContext",
                    "_ConcreteMarkDirtyOnSetProp",
                    "_ConcreteMarkDirtyOnSetState",
                    "_ConcreteMarkDirtyOnSetInheritedContext",
                }
            )
            {
                var setter = SetterOf(generated, property);
                Assert.Contains("System.Action onSetAction = () =>", setter);
                Assert.Contains("this.Engine.MarkNodeAsDirty(this);", setter);
            }
        }

        [Fact]
        public void DefaultFlags_EmitNoReconcileOrDirtySignal_Oracle()
        {
            var (_, generated) = GeneratorRunner.Run(DefaultFlagsFixture);

            Assert.DoesNotContain("ReconcileChildren", generated);
            Assert.DoesNotContain("MarkNodeAsDirty", generated);
            Assert.DoesNotContain("SignalInfo", generated);
            Assert.Contains("this.ActivateBehavior(@new);", generated);
        }

        /// <summary>
        /// Extracts the body of a generated #region by name. Regions are
        /// unique per emitted widget, and each region closes before the next
        /// one opens.
        /// </summary>
        private static string Region(string generated, string name)
        {
            var marker = $"#region {name}";
            var start = generated.IndexOf(marker, StringComparison.Ordinal);
            Assert.True(start >= 0, $"Region '{name}' not found in generated source.");
            var end = generated.IndexOf("#endregion", start, StringComparison.Ordinal);
            Assert.True(end > start, $"Region '{name}' is not closed.");
            return generated[start..end];
        }

        /// <summary>
        /// Extracts the setter body of a synchronized property by its emitted
        /// declaration name (e.g. "_AbstractReconcileOnSetProp").
        /// </summary>
        private static string SetterOf(string generated, string propertyName)
        {
            var start = generated.IndexOf($" {propertyName}\n", StringComparison.Ordinal);
            Assert.True(start >= 0, $"Property '{propertyName}' not found in generated source.");
            var end = generated.IndexOf("\n        }\n", start, StringComparison.Ordinal);
            Assert.True(end > start, $"Setter of '{propertyName}' not terminated.");
            return generated[start..end];
        }
    }
}
