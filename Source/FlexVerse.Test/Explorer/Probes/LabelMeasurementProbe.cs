// parents: @.frostline/graph/m-pytest-widgets.xml

using FlexVerse;
using FlexVerse.Yoga;
using UnityEngine;

namespace FlexVerse.Test.Explorer.Probes
{
    /// <summary>
    /// Label that exposes its content measurement callback for
    /// Tests/runtime/test_label_*: constraints in, content YogaSize out.
    /// </summary>
    public partial class LabelMeasurementProbe : Label
    {
        public YogaSize Measure(
            float width,
            MeasureMode widthMode,
            float height,
            MeasureMode heightMode
        ) => MeasureFunc(null, width, widthMode, height, heightMode);
    }
}
