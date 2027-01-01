// parents: @.frostline/graph/s-xunit.xml

using System;
using FlexVerse;
using UnityEngine;
using Xunit;

namespace FlexVerse.Test
{
    public class InheritedContextManagerTests
    {
        private sealed class TestWidget : Widget { }

        private static (WidgetTree Tree, InheritedContextManager Manager) CreateContext(string key)
        {
            var tree = new WidgetTree(new WidgetEngine(key));
            return (tree, new InheritedContextManager(tree));
        }

        private static Widget CreateChild(WidgetTree tree, Widget parent)
        {
            return tree.CreateInstance(new TestWidget(), parent);
        }

        [Fact]
        public void Key_UsesNameAndContextType_SoSameNameDifferentTypesDoNotCollide()
        {
            var (tree, manager) = CreateContext("ctx_key_types");
            var root = tree.CreateInstance(new TestWidget(), null);
            var child = CreateChild(tree, root);

            var intProvider = new StaticBehavior<int> { Target = 7 };
            var stringProvider = new StaticBehavior<string> { Target = "root" };
            manager.RegisterProvider<int>(root, "Value", intProvider);
            manager.RegisterProvider<string>(root, "Value", stringProvider);

            Behavior<int>? receivedInt = null;
            Behavior<string>? receivedString = null;
            manager.SubscribeConsumer<int>(child, "Value", value => receivedInt = value);
            manager.SubscribeConsumer<string>(child, "Value", value => receivedString = value);

            Assert.Same(intProvider, receivedInt);
            Assert.Same(stringProvider, receivedString);

            var leaf = CreateChild(tree, child);
            Behavior<string>? fallbackConsumer = null;
            var stringProvider2 = new StaticBehavior<string> { Target = "other" };
            manager.ReleaseInheritedContext<string>(root, "Value");
            manager.SubscribeConsumer<string>(leaf, "Value", value => fallbackConsumer = value);

            var fallback = Assert.IsType<StaticBehavior<string>>(fallbackConsumer);
            Assert.NotNull(fallback);
            Assert.NotSame(stringProvider, fallback);
            Assert.Null(fallback.Value);
            Assert.Same(intProvider, receivedInt);

            manager.RegisterProvider<string>(root, "Value", stringProvider2);
            Assert.Same(stringProvider2, fallbackConsumer);
            Assert.Same(intProvider, receivedInt);
        }

        [Fact]
        public void Consumer_RebindsToNearestCompatibleAncestor_WithShadowing()
        {
            var (tree, manager) = CreateContext("ctx_shadowing");
            var root = tree.CreateInstance(new TestWidget(), null);
            var middle = CreateChild(tree, root);
            var leaf = CreateChild(tree, middle);

            var rootValue = new StaticBehavior<int> { Target = 1 };
            var middleValue = new StaticBehavior<int> { Target = 2 };
            Behavior<int>? received = null;

            manager.RegisterProvider<int>(root, "Value", rootValue);
            manager.RegisterProvider<int>(middle, "Value", middleValue);
            manager.SubscribeConsumer<int>(leaf, "Value", value => received = value);
            Assert.Same(middleValue, received);

            var newRoot = new StaticBehavior<int> { Target = 3 };
            manager.RegisterProvider<int>(root, "Value", newRoot);
            Assert.Same(middleValue, received);

            var newMiddle = new StaticBehavior<int> { Target = 4 };
            manager.RegisterProvider<int>(middle, "Value", newMiddle);
            Assert.Same(newMiddle, received);

            manager.ReleaseInheritedContext<int>(middle, "Value");
            Assert.Same(newRoot, received);

            manager.ReleaseInheritedContext<int>(root, "Value");
            var fallback = Assert.IsType<StaticBehavior<int>>(received);
            Assert.Equal(0, fallback.Value);
        }

        [Fact]
        public void ConsumerWithoutProvider_GetsFreshStaticBehavior()
        {
            var (tree, manager) = CreateContext("ctx_fresh_fallback");
            var root = tree.CreateInstance(new TestWidget(), null);
            var firstChild = CreateChild(tree, root);
            var secondChild = CreateChild(tree, root);

            Behavior<int>? first = null;
            Behavior<int>? second = null;
            manager.SubscribeConsumer<int>(firstChild, "Missing", value => first = value);
            manager.SubscribeConsumer<int>(secondChild, "Missing", value => second = value);

            var firstFallback = Assert.IsType<StaticBehavior<int>>(first);
            var secondFallback = Assert.IsType<StaticBehavior<int>>(second);
            Assert.NotSame(firstFallback, secondFallback);
            Assert.Equal(0, firstFallback.Value);

            Behavior<int>? resubscribed = null;
            manager.SubscribeConsumer<int>(firstChild, "Missing", value => resubscribed = value);
            var resubscribedFallback = Assert.IsType<StaticBehavior<int>>(resubscribed);
            Assert.NotSame(firstFallback, resubscribedFallback);
        }

        [Fact]
        public void Resubscribe_ReleasesPreviousCallback()
        {
            var (tree, manager) = CreateContext("ctx_resubscribe");
            var root = tree.CreateInstance(new TestWidget(), null);
            var child = CreateChild(tree, root);

            var firstProvider = new StaticBehavior<int> { Target = 1 };
            manager.RegisterProvider<int>(root, "Value", firstProvider);

            var firstCalls = 0;
            var secondCalls = 0;
            Behavior<int>? received = null;
            manager.SubscribeConsumer<int>(
                child,
                "Value",
                value =>
                {
                    firstCalls++;
                    received = value;
                }
            );
            manager.SubscribeConsumer<int>(
                child,
                "Value",
                value =>
                {
                    secondCalls++;
                    received = value;
                }
            );

            Assert.Equal(1, firstCalls);
            Assert.Equal(1, secondCalls);
            Assert.Same(firstProvider, received);

            var secondProvider = new StaticBehavior<int> { Target = 2 };
            manager.RegisterProvider<int>(root, "Value", secondProvider);
            Assert.Equal(1, firstCalls);
            Assert.Equal(2, secondCalls);
            Assert.Same(secondProvider, received);
        }

        [Fact]
        public void ConsumerBecomingProvider_ReleasesCallbackAndKeepsDescendantsBound()
        {
            var (tree, manager) = CreateContext("ctx_become_provider");
            var root = tree.CreateInstance(new TestWidget(), null);
            var middle = CreateChild(tree, root);
            var leaf = CreateChild(tree, middle);

            var rootValue = new StaticBehavior<int> { Target = 1 };
            var middleValue = new StaticBehavior<int> { Target = 2 };
            var middleCalls = 0;
            Behavior<int>? middleReceived = null;
            Behavior<int>? leafReceived = null;

            manager.RegisterProvider<int>(root, "Value", rootValue);
            manager.SubscribeConsumer<int>(
                middle,
                "Value",
                value =>
                {
                    middleCalls++;
                    middleReceived = value;
                }
            );
            manager.SubscribeConsumer<int>(leaf, "Value", value => leafReceived = value);

            Assert.Same(rootValue, middleReceived);
            Assert.Same(rootValue, leafReceived);
            var callsBefore = middleCalls;

            manager.RegisterProvider<int>(middle, "Value", middleValue);
            Assert.Same(middleValue, leafReceived);

            var newRootValue = new StaticBehavior<int> { Target = 9 };
            manager.RegisterProvider<int>(root, "Value", newRootValue);
            Assert.Equal(callsBefore, middleCalls);
            Assert.Same(middleValue, leafReceived);

            var newMiddleValue = new StaticBehavior<int> { Target = 10 };
            manager.RegisterProvider<int>(middle, "Value", newMiddleValue);
            Assert.Equal(callsBefore, middleCalls);
            Assert.Same(newMiddleValue, leafReceived);
        }

        [Fact]
        public void Release_StopsNotificationsAndClearsProviderOwnership()
        {
            var (tree, manager) = CreateContext("ctx_release");
            var root = tree.CreateInstance(new TestWidget(), null);
            var child = CreateChild(tree, root);

            var provider = new StaticBehavior<int> { Target = 1 };
            var calls = 0;
            manager.RegisterProvider<int>(root, "Value", provider);
            manager.SubscribeConsumer<int>(child, "Value", _ => calls++);
            Assert.Equal(1, calls);
            Assert.Equal(Behavior.Lifecycle.Active, provider.State);

            manager.ReleaseInheritedContext<int>(child, "Value");
            var replacement = new StaticBehavior<int> { Target = 2 };
            manager.RegisterProvider<int>(root, "Value", replacement);
            Assert.Equal(1, calls);

            manager.ReleaseInheritedContext<int>(root, "Value");
            Assert.Equal(Behavior.Lifecycle.Inactive, provider.State);
            Assert.Equal(Behavior.Lifecycle.Inactive, replacement.State);
        }

        [Fact]
        public void NonGenericBehaviorContexts_AreKeyedByBehaviorType()
        {
            var (tree, manager) = CreateContext("ctx_non_generic");
            var root = tree.CreateInstance(new TestWidget(), null);
            var child = CreateChild(tree, root);

            var effect = new EffectBehavior();
            EffectBehavior? receivedEffect = null;
            manager.RegisterProvider<EffectBehavior>(root, "Effect", effect);
            manager.SubscribeConsumer<EffectBehavior>(
                child,
                "Effect",
                value => receivedEffect = value
            );
            Assert.Same(effect, receivedEffect);

            Behavior? receivedBehavior = null;
            manager.SubscribeConsumer<Behavior>(child, "Effect", value => receivedBehavior = value);
            Assert.IsType<NullBehavior>(receivedBehavior);
        }
    }
}
