// parents: @.frostline/graph/m-inherited-context.xml

using System;
using System.Collections.Generic;

namespace FlexVerse
{
    /// <summary>Resolves consumers to the nearest ancestor context provider. (M-INHERITED-CONTEXT)</summary>
    public class InheritedContextManager(WidgetTree widgetTree)
    {
        private readonly record struct ContextKey(string Name, Type Type);

        private interface IConsumerBinding
        {
            Behavior CreateFallback();

            void Deliver(Behavior behavior);

            void Release();
        }

        private sealed class ConsumerBinding<TBehavior>(
            Action<TBehavior> onUpdate,
            Func<Behavior> createFallback
        ) : IConsumerBinding
            where TBehavior : Behavior
        {
            private Action<TBehavior> _onUpdate = onUpdate;
            private readonly Func<Behavior> _createFallback = createFallback;

            public Behavior CreateFallback() => _createFallback();

            public void Deliver(Behavior behavior)
            {
                var callback = _onUpdate;
                if (callback is null)
                    return;
                callback(behavior as TBehavior);
            }

            public void Release()
            {
                _onUpdate = null!;
            }
        }

        private readonly WidgetTree _widgetTree = widgetTree;
        private readonly Dictionary<ContextKey, Dictionary<Widget, Behavior>> _providers = [];
        private readonly Dictionary<ContextKey, Dictionary<Widget, IConsumerBinding>> _consumers =
        [];

        /// <summary>Registers a typed provider and notifies descendants. (REQ-001)</summary>
        public void RegisterProvider<T>(Widget provider, string propertyName, Behavior<T> behavior)
        {
            RegisterProviderCore(provider, new ContextKey(propertyName, typeof(T)), behavior);
        }

        /// <summary>Registers a non-generic or derived behavior provider and notifies descendants.</summary>
        public void RegisterProvider<TBehavior>(
            Widget provider,
            string propertyName,
            TBehavior behavior
        )
            where TBehavior : Behavior
        {
            RegisterProviderCore(
                provider,
                new ContextKey(propertyName, typeof(TBehavior)),
                behavior
            );
        }

        /// <summary>Registers a provider for an untyped Behavior context.</summary>
        public void RegisterProvider(Widget provider, string propertyName, Behavior behavior)
        {
            RegisterProviderCore(
                provider,
                new ContextKey(propertyName, typeof(Behavior)),
                behavior
            );
        }

        /// <summary>Binds a typed consumer to the nearest provider. (REQ-001, REQ-002)</summary>
        public void SubscribeConsumer<T>(
            Widget consumer,
            string propertyName,
            Action<Behavior<T>> onUpdate
        )
        {
            SubscribeConsumerCore(
                consumer,
                new ContextKey(propertyName, typeof(T)),
                new ConsumerBinding<Behavior<T>>(onUpdate, () => new StaticBehavior<T>())
            );
        }

        /// <summary>Binds a non-generic or derived behavior consumer to the nearest provider.</summary>
        public void SubscribeConsumer<TBehavior>(
            Widget consumer,
            string propertyName,
            Action<TBehavior> onUpdate
        )
            where TBehavior : Behavior
        {
            SubscribeConsumerCore(
                consumer,
                new ContextKey(propertyName, typeof(TBehavior)),
                new ConsumerBinding<TBehavior>(onUpdate, CreateBehaviorFallback<TBehavior>)
            );
        }

        /// <summary>Binds an untyped Behavior consumer to the nearest provider.</summary>
        public void SubscribeConsumer(
            Widget consumer,
            string propertyName,
            Action<Behavior> onUpdate
        )
        {
            SubscribeConsumerCore(
                consumer,
                new ContextKey(propertyName, typeof(Behavior)),
                new ConsumerBinding<Behavior>(onUpdate, () => NullBehavior.Instance)
            );
        }

        /// <summary>Releases a typed provider or consumer registration.</summary>
        public void ReleaseInheritedContext<T>(Widget widget, string propertyName)
        {
            ReleaseInheritedContextCore(widget, new ContextKey(propertyName, typeof(T)));
        }

        /// <summary>Releases an untyped Behavior registration.</summary>
        public void ReleaseInheritedContext(Widget widget, string propertyName)
        {
            ReleaseInheritedContextCore(widget, new ContextKey(propertyName, typeof(Behavior)));
        }

        private static Behavior CreateBehaviorFallback<TBehavior>()
            where TBehavior : Behavior
        {
            return typeof(TBehavior) == typeof(Behavior) ? NullBehavior.Instance : null!;
        }

        private void RegisterProviderCore(Widget provider, ContextKey key, Behavior behavior)
        {
            Log.Info(
                "provider.registered",
                ("provider", provider),
                ("property", key.Name),
                ("type", key.Type),
                ("behavior", behavior)
            );
            UnsubscribeConsumer(provider, key);
            UpdateProviderState(provider, key, behavior);
            NotifyDescendants(provider, key);
        }

        private void SubscribeConsumerCore(
            Widget consumer,
            ContextKey key,
            IConsumerBinding binding
        )
        {
            Log.Info(
                "consumer.subscribed",
                ("consumer", consumer),
                ("property", key.Name),
                ("type", key.Type)
            );
            UnsubscribeConsumer(consumer, key);
            var provider = FindNearestProvider(consumer, key);
            BindConsumer(consumer, key, provider, binding);
        }

        private void ReleaseInheritedContextCore(Widget widget, ContextKey key)
        {
            Log.Debug(
                "context.released",
                ("widget", widget),
                ("property", key.Name),
                ("type", key.Type)
            );
            TryReleaseProvider(widget, key);
            UnsubscribeConsumer(widget, key);
        }

        private void UpdateProviderState(Widget provider, ContextKey key, Behavior behavior)
        {
            Log.Info(
                "provider.state.updated",
                ("provider", provider),
                ("property", key.Name),
                ("type", key.Type),
                ("behavior", behavior)
            );
            var registry = GetOrCreateProviderRegistry(key);

            if (registry.TryGetValue(provider, out var oldBehavior))
            {
                if (!ReferenceEquals(oldBehavior, behavior))
                {
                    provider.ReleaseBehavior(oldBehavior);
                }
            }

            if (
                behavior != null
                && !ReferenceEquals(registry.GetValueOrDefault(provider), behavior)
            )
            {
                provider.ActivateBehavior(behavior);
            }

            registry[provider] = behavior;
        }

        private void TryReleaseProvider(Widget provider, ContextKey key)
        {
            Log.Debug(
                "provider.released",
                ("provider", provider),
                ("property", key.Name),
                ("type", key.Type)
            );
            if (
                !_providers.TryGetValue(key, out var registry)
                || !registry.TryGetValue(provider, out var behavior)
            )
            {
                return;
            }

            provider.ReleaseBehavior(behavior);
            registry.Remove(provider);

            if (registry.Count == 0)
            {
                _providers.Remove(key);
            }

            NotifyDescendants(provider, key);
        }

        private void UnsubscribeConsumer(Widget consumer, ContextKey key)
        {
            if (
                _consumers.TryGetValue(key, out var bindings)
                && bindings.Remove(consumer, out var binding)
            )
            {
                binding.Release();
                if (bindings.Count == 0)
                {
                    _consumers.Remove(key);
                }
            }
        }

        private void NotifyDescendants(Widget root, ContextKey key)
        {
            var children = _widgetTree.GetChildInstances(root);
            for (var i = 0; i < children.Count; i++)
            {
                RebindDescendants(children[i], key);
            }
        }

        private void RebindDescendants(Widget node, ContextKey key)
        {
            if (node == null || IsProvider(node, key))
            {
                return;
            }

            if (
                _consumers.TryGetValue(key, out var bindings)
                && bindings.TryGetValue(node, out var binding)
            )
            {
                var provider = FindNearestProvider(node, key);
                BindConsumer(node, key, provider, binding);
            }

            var children = _widgetTree.GetChildInstances(node);
            for (var i = 0; i < children.Count; i++)
            {
                RebindDescendants(children[i], key);
            }
        }

        private void BindConsumer(
            Widget consumer,
            ContextKey key,
            Widget provider,
            IConsumerBinding binding
        )
        {
            Log.Info(
                "consumer.bound",
                ("consumer", consumer),
                ("provider", provider),
                ("property", key.Name),
                ("type", key.Type)
            );
            GetOrCreateConsumerBindings(key)[consumer] = binding;
            var behavior = ResolveBehavior(binding, provider, key);
            binding.Deliver(behavior);
        }

        private Behavior ResolveBehavior(IConsumerBinding binding, Widget provider, ContextKey key)
        {
            if (
                provider != null
                && _providers.TryGetValue(key, out var registry)
                && registry.TryGetValue(provider, out var behavior)
            )
            {
                return behavior;
            }
            return binding.CreateFallback();
        }

        private Widget FindNearestProvider(Widget consumer, ContextKey key)
        {
            if (!_providers.ContainsKey(key))
            {
                return null;
            }

            var current = _widgetTree.GetParentInstance(consumer);
            while (current != null)
            {
                if (IsProvider(current, key))
                {
                    return current;
                }
                current = _widgetTree.GetParentInstance(current);
            }
            return null;
        }

        private bool IsProvider(Widget widget, ContextKey key)
        {
            return _providers.TryGetValue(key, out var registry) && registry.ContainsKey(widget);
        }

        private Dictionary<Widget, Behavior> GetOrCreateProviderRegistry(ContextKey key)
        {
            if (!_providers.TryGetValue(key, out var registry))
            {
                registry = [];
                _providers[key] = registry;
            }
            return registry;
        }

        private Dictionary<Widget, IConsumerBinding> GetOrCreateConsumerBindings(ContextKey key)
        {
            if (!_consumers.TryGetValue(key, out var bindings))
            {
                bindings = [];
                _consumers[key] = bindings;
            }
            return bindings;
        }
    }
}
