// parents: @.frostline/graph/m-pytest.xml

using System.Collections.Generic;
using FlexVerse;

namespace FlexVerse.Test.Explorer.Probes
{
    /// <summary>
    /// Widget tree for Tests/compatibility/flexverse.tools: every reactive
    /// category the inspector must present (base Prop, derived Prop,
    /// override, State, FVP) plus an unannotated member it must ignore.
    /// </summary>
    public partial class InspectorProbeBase : Widget
    {
        [Prop]
        public virtual Behavior<float> InheritedSpeed { get; set; } = 3f;
    }

    public partial class InspectorProbeRoot : InspectorProbeBase
    {
        public override Behavior<float> InheritedSpeed
        {
            get => base.InheritedSpeed;
            set => base.InheritedSpeed = value;
        }

        [Prop]
        public Behavior<float> Speed { get; set; } = 2.5f;

        [State]
        public Behavior<float> Counter { get; set; } = 1f;

        [State]
        public Behavior<bool> ShowChild { get; set; } = true;

        [FVP]
        public Behavior<float> Baseline { get; set; } = 4f;

        public Behavior<float> Unannotated { get; set; } = 99f;

        public override IEnumerable<Widget> BuildRenderTree() =>
            ShowChild.Value
                ?
                [
                    new View
                    {
                        Key = "live-child",
                        Width = 80f.Point(),
                        Height = 24f.Point(),
                    },
                ]
                : [];
    }
}
