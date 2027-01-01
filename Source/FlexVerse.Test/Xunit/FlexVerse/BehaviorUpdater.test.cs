// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Collections.Generic;
using FlexVerse;
using Xunit;

namespace FlexVerse.Test
{
    public class BehaviorUpdaterTests
    {
        private sealed class CountingBehavior : Behavior
        {
            public int Updates;
            public float LastDelta;

            public override void Activate() => State = Lifecycle.Active;

            public override void Update(float deltaTime)
            {
                Updates++;
                LastDelta = deltaTime;
            }

            public override void UnionWith(Behavior source) { }

            public override bool SemEquals(Behavior other) => ReferenceEquals(this, other);

            public override Behavior CloneUntyped() => new CountingBehavior();
        }

        [Fact]
        public void SubscribeIsIdempotentAndUpdateForwardsDeltaOnce()
        {
            var updater = new BehaviorUpdater();
            var behavior = new CountingBehavior();

            updater.Subscribe(behavior);
            updater.Subscribe(behavior);
            updater.Update(1f / 60f);

            Assert.Equal(1, behavior.Updates);
            Assert.Equal(1f / 60f, behavior.LastDelta);
        }

        [Fact]
        public void UnsubscribeAndMassUnsubscribeStopUpdates()
        {
            var updater = new BehaviorUpdater();
            var behaviors = new List<CountingBehavior>();
            for (var i = 0; i < 32; i++)
            {
                var behavior = new CountingBehavior();
                behaviors.Add(behavior);
                updater.Subscribe(behavior);
            }

            updater.Update(0.02f);
            Assert.All(behaviors, b => Assert.Equal(1, b.Updates));

            updater.Unsubscribe(behaviors[0]);
            updater.Update(0.02f);
            Assert.Equal(1, behaviors[0].Updates);
            Assert.All(behaviors.GetRange(1, 31), b => Assert.Equal(2, b.Updates));

            foreach (var behavior in behaviors)
                updater.Unsubscribe(behavior);
            updater.Update(0.02f);
            Assert.Equal(1, behaviors[0].Updates);
            Assert.All(behaviors.GetRange(1, 31), b => Assert.Equal(2, b.Updates));
        }

        [Fact]
        public void ClearDropsAllSubscriptions()
        {
            var updater = new BehaviorUpdater();
            var first = new CountingBehavior();
            var second = new CountingBehavior();
            updater.Subscribe(first);
            updater.Subscribe(second);

            updater.Clear();
            updater.Update(0.02f);

            Assert.Equal(0, first.Updates);
            Assert.Equal(0, second.Updates);
        }

        [Fact]
        public void LongComputedChainIsMemoizedAndPropagatesOneUpdate()
        {
            var source = new StaticBehavior<int> { Target = 0 };
            source.Activate();
            var chain = new List<ComputedBehavior<int>>();
            Behavior<int> current = source;
            for (var i = 0; i < 64; i++)
            {
                var previous = current;
                current = previous.Select(value => value + 1);
                chain.Add((ComputedBehavior<int>)current);
                current.Activate();
            }

            Assert.Equal(64, current.Value);
            int updates = 0;
            chain[^1].OnUpdate += _ => updates++;

            source.Target = 1;
            Assert.Equal(65, current.Value);
            Assert.Equal(1, updates);

            source.Target = 2;
            Assert.Equal(66, current.Value);
            Assert.Equal(2, updates);
        }
    }
}
