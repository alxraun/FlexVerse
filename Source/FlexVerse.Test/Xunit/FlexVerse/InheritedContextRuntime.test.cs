// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using FlexVerse;
using FlexVerse.SourceGenerators;
using FlexVerse.Weaver;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Mono.Cecil;
using UnityEngine;
using Xunit;
using PropertyWeaverEngine = FlexVerse.Weaver.PropertyWeaver;

namespace FlexVerse.Test
{
    public class InheritedContextRuntimeTests
    {
        private const string FixtureSource = """
            using System.Collections.Generic;
            using FlexVerse;

            namespace FVContextRuntime
            {
                public partial class RuntimeProvider : Widget
                {
                    [Context(MarkDirtyOnUpdate = true, ReconcileOnSet = true)]
                    public Behavior<int> Value { get; set; } = 1;

                    public override IEnumerable<Widget> BuildRenderTree()
                    {
                        yield return new RuntimeConsumer();
                    }
                }

                public partial class RuntimeConsumer : Widget
                {
                    [Context(MarkDirtyOnUpdate = true, ReconcileOnSet = true)]
                    public Behavior<int> Value { get; set; }

                    public override IEnumerable<Widget> BuildRenderTree()
                    {
                        yield break;
                    }
                }

                public partial class BranchProvider : Widget
                {
                    [Context(MarkDirtyOnUpdate = true)]
                    public Behavior<int> Value { get; set; } = 1;

                    public override IEnumerable<Widget> BuildRenderTree()
                    {
                        yield return new BranchConsumer();
                    }
                }

                public partial class BranchConsumer : Widget
                {
                    [Context(MarkDirtyOnUpdate = true)]
                    public Behavior<int> Value { get; set; }

                    public override IEnumerable<Widget> BuildRenderTree()
                    {
                        yield return new BranchLeaf();
                    }
                }

                public partial class BranchLeaf : Widget
                {
                    [Context(MarkDirtyOnUpdate = true)]
                    public Behavior<int> Value { get; set; }

                    public override IEnumerable<Widget> BuildRenderTree()
                    {
                        yield break;
                    }
                }
            }
            """;

        private static readonly Lazy<Assembly> LazyFixture = new(CompileFixture);

        [Fact]
        public void GeneratedContext_RebindsUpdatesEventsAndCleansOnlyOwnSubscriptions()
        {
            var assembly = LazyFixture.Value;
            var providerType = assembly.GetType("FVContextRuntime.RuntimeProvider")!;
            var engine = new WidgetEngine("ctx_runtime_" + Guid.NewGuid().ToString("N"));
            var providerDefinition = Assert.IsAssignableFrom<Widget>(
                Activator.CreateInstance(providerType)
            );

            engine.ProcessUI(providerDefinition, new Rect(0, 0, 100, 100));
            var providerInstance = engine.GetRoot();
            var consumerInstance = engine.GetChildren(providerInstance).Single();

            var providerBehavior = GetValue(providerInstance);
            var consumerBehavior = GetValue(consumerInstance);
            Assert.Same(providerBehavior, consumerBehavior);

            var changes = 0;
            var consumerRef = consumerInstance.GetProperty("Value")!;
            consumerRef.Changed += () => changes++;

            var firstBehavior = new StaticBehavior<int> { Duration = 1f, Target = 10 };
            var registry = FlexVerseRoot.Instance.BehaviorRegistry;
            registry.Increment(firstBehavior);
            SetValue(providerInstance, firstBehavior);
            Assert.Same(firstBehavior, GetValue(consumerInstance));
            Assert.Equal(1, changes);
            Assert.Equal(2, HandlerCount(firstBehavior));

            var foreignCalls = 0;
            Action<float> foreign = _ => foreignCalls++;
            firstBehavior.OnUpdate += foreign;
            Assert.Equal(3, HandlerCount(firstBehavior));

            var resubscribeHook = CreateHook(
                consumerInstance.GetType(),
                consumerInstance,
                "_UpdateValueFromAncestor"
            );
            engine.InheritedContextManager.SubscribeConsumer<int>(
                consumerInstance,
                "Value",
                resubscribeHook
            );
            Assert.Equal(3, HandlerCount(firstBehavior));

            var secondBehavior = new StaticBehavior<int> { Duration = 1f, Target = 20 };
            SetValue(providerInstance, secondBehavior);
            Assert.Same(secondBehavior, GetValue(consumerInstance));
            Assert.Equal(3, changes);
            Assert.Equal(1, HandlerCount(firstBehavior));
            firstBehavior.Update(0.25f);
            Assert.Equal(1, foreignCalls);
            Assert.Equal(2, HandlerCount(secondBehavior));

            var consumerProviderValue = new StaticBehavior<int> { Duration = 1f, Target = 30 };
            SetValue(consumerInstance, consumerProviderValue);
            Assert.Same(consumerProviderValue, GetValue(consumerInstance));
            Assert.Equal(1, HandlerCount(secondBehavior));
            Assert.Equal(1, HandlerCount(consumerProviderValue));

            var thirdProviderValue = new StaticBehavior<int> { Target = 40 };
            SetValue(providerInstance, thirdProviderValue);
            Assert.Same(consumerProviderValue, GetValue(consumerInstance));
            Assert.Equal(1, HandlerCount(consumerProviderValue));

            var foreignOnConsumerProviderCalls = 0;
            Action<float> consumerForeign = _ => foreignOnConsumerProviderCalls++;
            consumerProviderValue.OnUpdate += consumerForeign;
            Assert.Equal(2, HandlerCount(consumerProviderValue));
            registry.Increment(consumerProviderValue);

            engine.Shutdown();
            Assert.Equal(1, HandlerCount(consumerProviderValue));
            consumerProviderValue.Update(0.25f);
            Assert.Equal(1, foreignOnConsumerProviderCalls);
            Assert.True(registry.Decrement(consumerProviderValue));
            Assert.True(registry.Decrement(firstBehavior));
        }

        [Fact]
        public void BehaviorConsumer_BecomesProviderWhenAssignedConcreteTweenBehavior()
        {
            var assembly = LazyFixture.Value;
            var providerType = assembly.GetType("FVContextRuntime.BranchProvider")!;
            var engine = new WidgetEngine("ctx_runtime_branch_" + Guid.NewGuid().ToString("N"));
            var providerDefinition = Assert.IsAssignableFrom<Widget>(
                Activator.CreateInstance(providerType)
            );

            engine.ProcessUI(providerDefinition, new Rect(0, 0, 100, 100));
            var providerInstance = engine.GetRoot();
            var consumerInstance = engine.GetChildren(providerInstance).Single();
            var leafInstance = engine.GetChildren(consumerInstance).Single();

            var rootBehavior = GetValue(providerInstance);
            Assert.Same(rootBehavior, GetValue(consumerInstance));
            Assert.Same(rootBehavior, GetValue(leafInstance));

            var tween = Animate.State(30);
            Assert.IsType<TweenBehavior<int>>(tween);
            SetValue(consumerInstance, tween);

            Assert.Same(tween, GetValue(consumerInstance));
            Assert.Same(tween, GetValue(leafInstance));
            Assert.Equal(Behavior.Lifecycle.Active, tween.State);

            var nextRoot = new StaticBehavior<int> { Target = 40 };
            SetValue(providerInstance, nextRoot);
            Assert.Same(tween, GetValue(consumerInstance));
            Assert.Same(tween, GetValue(leafInstance));

            engine.Shutdown();
        }

        private static Behavior<int> GetValue(Widget instance)
        {
            var property = instance
                .GetType()
                .GetProperty("Value", BindingFlags.Public | BindingFlags.Instance)!;
            return (Behavior<int>)property.GetValue(instance)!;
        }

        private static void SetValue(Widget instance, Behavior<int> value)
        {
            var property = instance
                .GetType()
                .GetProperty("Value", BindingFlags.Public | BindingFlags.Instance)!;
            property.SetValue(instance, value);
        }

        private static int HandlerCount(Behavior behavior)
        {
            var field = typeof(Behavior).GetField(
                "_onUpdate",
                BindingFlags.NonPublic | BindingFlags.Instance
            )!;
            var handlers = field.GetValue(behavior) as Delegate;
            return handlers?.GetInvocationList().Length ?? 0;
        }

        private static Action<Behavior<int>> CreateHook(
            Type type,
            object instance,
            string methodName
        )
        {
            var method = type.GetMethod(
                methodName,
                BindingFlags.NonPublic | BindingFlags.Instance
            )!;
            return (Action<Behavior<int>>)
                Delegate.CreateDelegate(typeof(Action<Behavior<int>>), instance, method);
        }

        private static Assembly CompileFixture()
        {
            var weave = new WeaveFixture("flexverse-context-runtime-");
            try
            {
                var assemblyPath = weave.PathFor("ContextRuntimeFixture.dll");
                var declaredTree = CSharpSyntaxTree.ParseText(
                    FixtureSource,
                    new CSharpParseOptions(LanguageVersion.Latest)
                );
                var references = TestPaths
                    .FlexVerseFixtureRefs()
                    .Select(r => (MetadataReference)MetadataReference.CreateFromFile(r))
                    .ToList();
                var declarationCompilation = CSharpCompilation.Create(
                    "ContextRuntimeFixture",
                    new[] { declaredTree },
                    references,
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                );

                var driver = CSharpGeneratorDriver.Create(
                    new[] { new FlexVerseGenerator().AsSourceGenerator() }
                );
                var driverResult = driver.RunGeneratorsAndUpdateCompilation(
                    declarationCompilation,
                    out _,
                    out _
                );
                var generatedTrees = driverResult
                    .GetRunResult()
                    .Results.SelectMany(result => result.GeneratedSources)
                    .Where(source => source.HintName.EndsWith(".g.cs", StringComparison.Ordinal))
                    .Where(source => source.SourceText.Length > 0)
                    .Select(source =>
                        CSharpSyntaxTree.ParseText(
                            source.SourceText.ToString(),
                            new CSharpParseOptions(LanguageVersion.Latest)
                        )
                    )
                    .ToList();

                var compilation = CSharpCompilation.Create(
                    "ContextRuntimeFixture",
                    new SyntaxTree[] { declaredTree }.Concat(generatedTrees),
                    references,
                    new CSharpCompilationOptions(
                        OutputKind.DynamicallyLinkedLibrary,
                        optimizationLevel: OptimizationLevel.Release
                    )
                );
                var emit = compilation.Emit(assemblyPath);
                Assert.True(
                    emit.Success,
                    "Context runtime fixture must compile: "
                        + string.Join("; ", emit.Diagnostics.Select(d => d.GetMessage()))
                );

                weave.CopyFlexVerseDll();
                var resolver = new DefaultAssemblyResolver();
                resolver.AddSearchDirectory(weave.DirectoryPath);
                using var module = ModuleDefinition.ReadModule(
                    assemblyPath,
                    new ReaderParameters { AssemblyResolver = resolver }
                );
                var weaver = new PropertyWeaverEngine
                {
                    AssemblyFilePath = assemblyPath,
                    ModuleDefinition = module,
                    ErrorHandler = message => Assert.Fail("weaver error: " + message),
                };
                weaver.Execute();
                var wovenPath = weave.PathFor("ContextRuntimeFixture.woven.dll");
                module.Write(wovenPath, new WriterParameters { WriteSymbols = false });
                return Assembly.Load(File.ReadAllBytes(wovenPath));
            }
            finally
            {
                weave.Dispose();
            }
        }
    }
}
