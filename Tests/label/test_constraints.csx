#load "../lib/assert.csx"
using FlexVerse;
using FlexVerse.Yoga;
using FlexVerse.Test.Explorer.Probes;

foreach (var wrap in new[] { false, true })
foreach (var text in new[] { "", "A long sentence with several words and an explicit\nline break." })
{
    var label = new LabelMeasurementProbe { Content = text, TextWrap = wrap };
    var exact = label.Measure(80f, MeasureMode.Exactly, 10f, MeasureMode.Exactly);
    Assert.True(exact.Width == 80f && exact.Height == 10f,
        $"exact content size must be 80x10: wrap={wrap}, text='{text}'");
    var maximum = label.Measure(80f, MeasureMode.AtMost, 10f, MeasureMode.AtMost);
    Assert.True(maximum.Width >= 0f && maximum.Width <= 80f && maximum.Height >= 0f && maximum.Height <= 10f,
        $"AtMost content size must fit 80x10: wrap={wrap}");
    var zero = label.Measure(0f, MeasureMode.AtMost, 0f, MeasureMode.AtMost);
    Assert.True(zero.Width == 0f && zero.Height == 0f, "zero bounds must produce zero content size");
}
