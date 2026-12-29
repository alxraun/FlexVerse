using System.Collections.Generic;
using FlexVerse;
using Xunit;

namespace FlexVerse.Test
{
    public class TweenBehaviorRetargetTests
    {
        private static TweenBehavior<float> CreateTween()
        {
            return new TweenBehavior<float>
            {
                Target = 10f,
                Duration = 1f,
                MinDuration = 0f,
                MaxDuration = 5f,
                Easing = Easing.Linear,
            };
        }

        [Fact]
        public void Retarget_ContinuesFromCurrentValue_WithoutRestartingFromScratch()
        {
            var tween = CreateTween();
            tween.Activate();

            tween.Update(0.25f);
            Assert.Equal(2.5f, tween.Value, 5f);

            tween.Target = 20f;

            tween.Update(0f);
            Assert.Equal(2.5f, tween.Value, 5f);

            tween.Update(0.875f);
            Assert.Equal(11.25f, tween.Value, 5f);
        }

        [Fact]
        public void Retarget_PreservesElapsedTimeSemantics_AndFinishesExactlyAtTarget()
        {
            var tween = CreateTween();
            var completeReports = 0;
            tween.OnComplete += () => completeReports++;

            tween.Activate();
            tween.Update(0.25f);
            tween.Target = 20f;

            tween.Update(1.75f);

            Assert.Equal(1, completeReports);
            Assert.Equal(20f, tween.Value, 5f);
            Assert.False(tween.IsUpdating);
        }

        [Fact]
        public void Retarget_SameTarget_DoesNotRestartTimeline()
        {
            var tween = CreateTween();
            var progressReports = new List<float>();
            tween.OnUpdate += p => progressReports.Add(p);

            tween.Activate();
            tween.Update(0.25f);

            tween.Target = 10f;
            tween.Update(0.75f);

            Assert.Equal(10f, tween.Value, 5f);
            Assert.False(tween.IsUpdating);
            Assert.Equal(1f, progressReports[^1], 5f);
            Assert.True(
                progressReports.Count >= 2,
                "updates must keep flowing on the original schedule"
            );
        }
    }
}
