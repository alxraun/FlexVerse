#load "../lib/assert.csx"
using FlexVerse;
using FlexVerse.Yoga;
using FlexVerse.Test.Explorer.Probes;
using Verse;

var font = Text.Font;
var label = new LabelMeasurementProbe { Content = "x", TextWrap = false, Font = font };
var anchor = Text.Anchor;
var wrap = Text.WordWrap;
var natural = label.Measure(float.NaN, MeasureMode.Undefined, float.NaN, MeasureMode.Undefined);
label.MinWidth = 500f.Point();
label.MinHeight = 500f.Point();
label.PaddingAll = 20f.Point();
label.Font = font == GameFont.Small ? GameFont.Medium : GameFont.Small;
label.Measure(80f, MeasureMode.Exactly, 10f, MeasureMode.AtMost);
Assert.True(Text.Font == font && Text.Anchor == anchor && Text.WordWrap == wrap,
    "measurement must restore the caller's text globals");
label.Font = font;
var content = label.Measure(float.NaN, MeasureMode.Undefined, float.NaN, MeasureMode.Undefined);
Assert.True(Math.Abs(content.Width - natural.Width) < 0.01f && Math.Abs(content.Height - natural.Height) < 0.01f,
    "box min sizes and padding must not be applied inside the content measurement callback");
