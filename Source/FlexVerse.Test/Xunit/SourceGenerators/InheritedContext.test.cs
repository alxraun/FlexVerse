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
                    [Context] public TweenBehavior<int> GenericConcreteConsumer { get; set; }
                    [Context] public Behavior NonGenericAbstractConsumer { get; set; }
                    [Context] public EffectBehavior NonGenericConcreteConsumer { get; set; }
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
                "SubscribeConsumer<int>(this, nameof(GenericConcreteConsumer), _UpdateGenericConcreteConsumerFromAncestor);",
                init
            );
            Assert.Contains(
                "SubscribeConsumer<Behavior>(this, nameof(NonGenericAbstractConsumer), _UpdateNonGenericAbstractConsumerFromAncestor);",
                init
            );
            Assert.Contains(
                "SubscribeConsumer<EffectBehavior>(this, nameof(NonGenericConcreteConsumer), _UpdateNonGenericConcreteConsumerFromAncestor);",
                init
            );

            var context = Region(generated, "InheritedContext");
            Assert.Contains(
                "protected void _UpdateGenericConcreteConsumerFromAncestor(Behavior<int> value)",
                context
            );
            Assert.Contains("_genericConcreteConsumer = value as TweenBehavior<int>;", context);
            Assert.Contains(
                "protected void _UpdateNonGenericAbstractConsumerFromAncestor(Behavior value)",
                context
            );
            Assert.Contains(
                "protected void _UpdateNonGenericConcreteConsumerFromAncestor(EffectBehavior value)",
                context
            );
            Assert.Contains(
                "RegisterProvider<int>(this, nameof(GenericConcreteProvider), @new);",
                context
            );
            Assert.Contains(
                "RegisterProvider<Behavior>(this, nameof(NonGenericAbstractProvider), @new);",
                context
            );
            Assert.Contains(
                "RegisterProvider<EffectBehavior>(this, nameof(NonGenericConcreteProvider), @new);",
                context
            );

            var deinit = Region(generated, "DeinitInheritedContext");
            Assert.Contains(
                "ReleaseInheritedContext<int>(this, nameof(GenericConcreteConsumer));",
                deinit
            );
            Assert.Contains(
                "ReleaseInheritedContext<Behavior>(this, nameof(NonGenericAbstractConsumer));",
                deinit
            );
            Assert.Contains(
                "ReleaseInheritedContext<EffectBehavior>(this, nameof(NonGenericConcreteConsumer));",
                deinit
            );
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
