// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Linq;
using FlexVerse.SourceGenerators.Widgets.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace FlexVerse.Test.SourceGenerators
{
    public class InheritedContextGeneratorTests
    {
        [Theory]
        [InlineData("", false)]
        [InlineData("   ", false)]
        [InlineData("null", false)]
        [InlineData("default", false)]
        [InlineData("default()", false)]
        [InlineData("1", true)]
        [InlineData("Color.cyan", true)]
        public void Initializer_ClassifiesProviderOnlyForExplicitValue(string raw, bool expected)
        {
            Assert.Equal(expected, new Initializer(raw).IsDefined);
        }

        private const string RolesFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class RoleWidget : Widget
                {
                    [Context] public Behavior<int> Provider { get; set; } = 1;
                    [Context] public Behavior<int> Consumer { get; set; }
                    [Context] public Behavior<int> NullConsumer { get; set; } = null;
                    [Context] public Behavior<int> DefaultConsumer { get; set; } = default;
                }
            }
            """;

        private const string ShapeFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class ShapeWidget : Widget
                {
                    [Context] public Behavior<int> GenericAbstractProvider { get; set; } = 1;
                    [Context] public TweenBehavior<int> GenericConcreteProvider { get; set; } =
                        Animate.State(1);
                    [Context] public Behavior NonGenericAbstractProvider { get; set; } =
                        Effect.Create();
                    [Context] public EffectBehavior NonGenericConcreteProvider { get; set; } =
                        Effect.Create();

                    [Context] public Behavior<int> GenericAbstractConsumer { get; set; }
                    [Context] public Behavior NonGenericAbstractConsumer { get; set; }
                }
            }
            """;

        private const string InvalidConsumerFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class InvalidConsumerWidget : Widget
                {
                    [Context] public TweenBehavior<int> Tween { get; set; }
                    [Context(ReconcileOnSet = true)] public EffectBehavior Effect { get; set; }
                    [Context(MarkDirtyOnUpdate = true)] public TweenBehavior<int> NullTween { get; set; } =
                        null;
                    [Context(ReconcileOnUpdate = true)] public EffectBehavior DefaultEffect { get; set; } =
                        default;
                }
            }
            """;

        private const string ConcreteProviderFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class ConcreteProviderWidget : Widget
                {
                    [Context(ReconcileOnSet = true)] public TweenBehavior<int> Tween { get; set; } =
                        Animate.State(1);
                    [Context(MarkDirtyOnUpdate = true)] public EffectBehavior Effect { get; set; } =
                        FlexVerse.Effect.Create();
                    [Context(ReconcileOnUpdate = true)] public Behavior Untyped { get; set; } =
                        FlexVerse.Effect.Create();
                }
            }
            """;

        private const string CleanupFixture = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class CleanupProvider : Widget
                {
                    [Context(MarkDirtyOnUpdate = true, ReconcileOnSet = true)]
                    public Behavior<int> Value { get; set; } = 1;
                }

                public partial class CleanupConsumer : Widget
                {
                    [Context(ReconcileOnUpdate = true, MarkDirtyOnSet = true)]
                    public Behavior<int> Value { get; set; }
                }
            }
            """;

        private const string LegacyAttributeFixtureTemplate = """
            using FlexVerse;

            namespace FVGen
            {
                public partial class LegacyWidget : Widget
                {
                    [LegacyContextPlaceholder] public Behavior<int> Value { get; set; }
                }
            }
            """;

        [Fact]
        public void ContextAttribute_ClassifiesRoleByInitializer()
        {
            var result = GeneratorRunner.Run(RolesFixture);
            result.AssertNoErrors();
            var generated = result.GeneratedSource;

            var init = Region(generated, "InitInheritedContext");
            Assert.DoesNotContain("Provider", init);
            Assert.Contains(
                "SubscribeConsumer<int>(this, nameof(Consumer), _UpdateConsumerFromAncestor);",
                init
            );
            Assert.Contains(
                "SubscribeConsumer<int>(this, nameof(NullConsumer), _UpdateNullConsumerFromAncestor);",
                init
            );
            Assert.Contains(
                "SubscribeConsumer<int>(this, nameof(DefaultConsumer), _UpdateDefaultConsumerFromAncestor);",
                init
            );

            var context = Region(generated, "InheritedContext");
            Assert.Contains("protected Behavior<int> _provider = 1;", context);
            Assert.Contains("protected Behavior<int> _consumer;", context);
            Assert.Contains("protected Behavior<int> _nullConsumer;", context);
            Assert.Contains("protected Behavior<int> _defaultConsumer;", context);
            Assert.DoesNotContain("protected Behavior<int> _nullConsumer =", context);
            Assert.DoesNotContain("protected Behavior<int> _defaultConsumer =", context);
            Assert.Contains("RegisterProvider<int>(this, nameof(Provider), @new);", context);

            var deinit = Region(generated, "DeinitInheritedContext");
            foreach (
                var name in new[] { "Provider", "Consumer", "NullConsumer", "DefaultConsumer" }
            )
            {
                Assert.Contains($"ReleaseInheritedContext<int>(this, nameof({name}));", deinit);
            }
        }

        [Fact]
        public void TypedContextCalls_CoverConcreteAndNonGenericShapes()
        {
            var result = GeneratorRunner.Run(ShapeFixture);
            result.AssertNoErrors();
            var generated = result.GeneratedSource;

            var init = Region(generated, "InitInheritedContext");
            Assert.Contains(
                "SubscribeConsumer<int>(this, nameof(GenericAbstractConsumer), _UpdateGenericAbstractConsumerFromAncestor);",
                init
            );
            Assert.Contains(
                "SubscribeConsumer(this, nameof(NonGenericAbstractConsumer), _UpdateNonGenericAbstractConsumerFromAncestor);",
                init
            );

            var context = Region(generated, "InheritedContext");
            Assert.Contains(
                "protected void _UpdateGenericAbstractConsumerFromAncestor(Behavior<int> value)",
                context
            );
            Assert.Contains(
                "protected void _UpdateNonGenericAbstractConsumerFromAncestor(Behavior value)",
                context
            );
            Assert.Contains(
                "protected void _UpdateGenericConcreteProviderFromAncestor(TweenBehavior<int> value)",
                context
            );
            Assert.Contains("_genericConcreteProvider = value;", context);
            Assert.Contains(
                "protected void _UpdateNonGenericConcreteProviderFromAncestor(EffectBehavior value)",
                context
            );
            Assert.Contains("_nonGenericConcreteProvider = value;", context);
            Assert.Contains(
                "RegisterProvider<int>(this, nameof(GenericConcreteProvider), @new);",
                context
            );
            Assert.Contains(
                "RegisterProvider(this, nameof(NonGenericAbstractProvider), @new);",
                context
            );
            Assert.Contains(
                "RegisterProvider(this, nameof(NonGenericConcreteProvider), @new);",
                context
            );
            Assert.DoesNotContain(" as ", context);

            var deinit = Region(generated, "DeinitInheritedContext");
            Assert.Contains(
                "ReleaseInheritedContext<int>(this, nameof(GenericConcreteProvider));",
                deinit
            );
            Assert.Contains(
                "ReleaseInheritedContext(this, nameof(NonGenericConcreteProvider));",
                deinit
            );
            Assert.Contains(
                "ReleaseInheritedContext(this, nameof(NonGenericAbstractConsumer));",
                deinit
            );
        }

        [Fact]
        public void ConcreteContextConsumers_ReportFV0003WithReplacementSuggestion()
        {
            var result = GeneratorRunner.Run(InvalidConsumerFixture);
            var diagnostics = result.Diagnostics.Where(d => d.Id == "FV0003").ToList();

            Assert.Equal(4, diagnostics.Count);
            Assert.All(diagnostics, d => Assert.Equal(DiagnosticSeverity.Error, d.Severity));
            Assert.All(diagnostics, d => Assert.True(d.Location.IsInSource));

            var tween = Assert.Single(diagnostics, d => d.GetMessage().Contains("'Tween'"));
            Assert.Contains("'TweenBehavior<int>'", tween.GetMessage());
            Assert.Contains("use 'Behavior<int>' instead", tween.GetMessage());
            Assert.Equal(
                "Tween",
                tween.Location.SourceTree!.GetText().ToString(tween.Location.SourceSpan)
            );

            var effect = Assert.Single(diagnostics, d => d.GetMessage().Contains("'Effect'"));
            Assert.Contains("'EffectBehavior'", effect.GetMessage());
            Assert.Contains("use 'Behavior' instead", effect.GetMessage());

            var nullTween = Assert.Single(
                diagnostics,
                d => d.GetMessage().Contains("'NullTween'")
            );
            Assert.Contains("use 'Behavior<int>' instead", nullTween.GetMessage());

            var defaultEffect = Assert.Single(
                diagnostics,
                d => d.GetMessage().Contains("'DefaultEffect'")
            );
            Assert.Contains("use 'Behavior' instead", defaultEffect.GetMessage());

            Assert.DoesNotContain("#region InheritedContext", result.GeneratedSource);
        }

        [Fact]
        public void ConcreteContextProvidersWithArguments_RemainSupported()
        {
            var result = GeneratorRunner.Run(ConcreteProviderFixture);
            result.AssertNoErrors();
            Assert.DoesNotContain(result.Diagnostics, d => d.Id == "FV0003");
            var generated = result.GeneratedSource;

            var context = Region(generated, "InheritedContext");
            Assert.Contains("RegisterProvider<int>(this, nameof(Tween), @new);", context);
            Assert.Contains("RegisterProvider(this, nameof(Effect), @new);", context);
            Assert.Contains(
                "protected void _UpdateTweenFromAncestor(TweenBehavior<int> value)",
                context
            );
            Assert.Contains("_tween = value;", context);
            Assert.Contains(
                "protected void _UpdateEffectFromAncestor(EffectBehavior value)",
                context
            );
            Assert.Contains("_effect = value;", context);
            Assert.DoesNotContain(" as ", context);

            var deinit = Region(generated, "DeinitInheritedContext");
            Assert.Contains("ReleaseInheritedContext<int>(this, nameof(Tween));", deinit);
            Assert.Contains("ReleaseInheritedContext(this, nameof(Effect));", deinit);
            Assert.Contains("ReleaseInheritedContext(this, nameof(Untyped));", deinit);
        }

        [Fact]
        public void ContextUpdateSubscriptions_AreTrackedDetachedAndReactive()
        {
            var result = GeneratorRunner.Run(CleanupFixture);
            result.AssertNoErrors();
            var generated = result.GeneratedSource;

            Assert.Contains(
                "this._valueContextUpdateSource.OnUpdate -= this._valueContextUpdateHandler;",
                generated
            );
            Assert.Contains(
                "System.Action<float> contextUpdateHandler = (_) => this.Engine.Post(new SignalInfo(this, onUpdateAction));",
                generated
            );
            Assert.Contains("@new.OnUpdate += contextUpdateHandler;", generated);
            Assert.Contains("value.OnUpdate += contextUpdateHandler;", generated);
            Assert.Contains("this.DetachValueContextUpdate();", generated);
            Assert.Contains("this.Engine.ReconcileChildren(this);", generated);
            Assert.Contains("this.Engine.MarkNodeAsDirty(this);", generated);
            Assert.DoesNotContain("Refs.Set", generated);
        }

        [Fact]
        public void LegacyAttributeName_IsRemovedWithoutAlias()
        {
            var legacyName = "Inherited" + "Context";
            var result = GeneratorRunner.Run(
                LegacyAttributeFixtureTemplate.Replace("LegacyContextPlaceholder", legacyName)
            );

            Assert.Contains(
                result.Errors,
                d => d.Id == "CS0246" && d.GetMessage().Contains(legacyName)
            );
            Assert.DoesNotContain("RegisterProvider", result.GeneratedSource);
        }

        private static string Region(string generated, string name)
        {
            var marker = $"#region {name}";
            var start = generated.IndexOf(marker, StringComparison.Ordinal);
            Assert.True(start >= 0, $"Region '{name}' not found in generated source.");
            var end = generated.IndexOf("#endregion", start, StringComparison.Ordinal);
            Assert.True(end > start, $"Region '{name}' is not closed.");
            return generated[start..end];
        }
    }
}
