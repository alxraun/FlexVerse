#load "../lib/assert.csx"
using FlexVerse;

// The only tween fact the offline suite cannot prove: the live frame loop
// drives a subscribed behavior to completion with real Time.deltaTime.
var tween = new TweenBehavior<float> { Value = 0f, Target = 3f, Duration = 1f };
var completions = 0;
tween.OnComplete += () => completions++;
tween.Activate();
var updater = FlexVerseRoot.Instance.BehaviorUpdater;
updater.Subscribe(tween);
try
{
    for (var waited = 0; waited < 300 && completions == 0; waited += 10)
        await Rwh.WaitFrames(10);
    Assert.Equal(1, completions);
    Assert.True(Math.Abs(tween.Value - 3f) < 0.001f, $"value {tween.Value}");
}
finally
{
    updater.Unsubscribe(tween);
}
