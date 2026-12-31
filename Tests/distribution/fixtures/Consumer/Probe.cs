using System;
using FlexVerse;
using UnityEngine;
using Verse;

namespace Consumer;

public sealed class ConsumerSettings : ModSettings { }

public sealed class ConsumerMod : Mod
{
    public ConsumerMod(ModContentPack content) : base(content)
    {
        GetSettings<ConsumerSettings>();
    }

    public override string SettingsCategory() => Content.PackageId;
}

public partial class Probe : Window
{
    [FVP] public Behavior<float> Value { get; set; } = 1f;

    public static Type Runtime => typeof(FlexVerseRoot);
    public static int Roots => UnityEngine.Object.FindObjectsOfType<FlexVerseRoot>().Length;
    public int Clicks;
    public int Frames => tick.Count;
    public bool Duplicate => tick.Duplicate;
    private readonly Tick tick = new();
    private readonly Button button;

    public Probe()
    {
        button = new Button
        {
            Label = "Probe",
            Width = 100f.Percent(),
            Height = 100f.Percent(),
            OnClick = new Action(() => Clicks++),
        };
        FlexVerseRoot.Instance.BehaviorUpdater.Subscribe(tick);
    }

    public override Vector2 InitialSize => new(260f, 140f);

    public override void DoWindowContents(Rect rect)
        => FVUI.Render(GetType().Assembly.GetName().Name, rect, button);

    public override void PostClose()
    {
        FlexVerseRoot.Instance.BehaviorUpdater.Unsubscribe(tick);
        FVUI.Release(GetType().Assembly.GetName().Name);
        base.PostClose();
    }

    private sealed class Tick : Behavior
    {
        public int Count;
        public bool Duplicate;
        private int last = -1;

        public override void Update(float deltaTime)
        {
            Duplicate |= last == Time.frameCount;
            last = Time.frameCount;
            Count++;
        }

        public override void Activate() { }
        public override void UnionWith(Behavior source) { }
        public override bool SemEquals(Behavior other) => ReferenceEquals(this, other);
        public override Behavior CloneUntyped() => new Tick();
    }
}
