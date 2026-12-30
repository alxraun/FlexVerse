// parents: @.frostline/graph/m-flexbox.xml
// C# port of Meta's Yoga layout engine enums.
// Ported from yoga/enums/*.h
// Public user-facing enums (Align, FlexDirections, etc.) moved to root FlexVerse.
// AI-HINT: Internal enums and Yoga-only public options used by the algorithm.

#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlexVerse.Yoga;

internal enum YogaBoxSizing
{
    BorderBox = 0,
    ContentBox = 1,
}

internal enum YogaDimension
{
    Width = 0,
    Height = 1,
}

internal enum YogaPhysicalEdge
{
    Left = 0,
    Top = 1,
    Right = 2,
    Bottom = 3,
}

[Flags]
public enum YogaErrata : uint
{
    None = 0,
    StretchFlexBasis = 1,
    AbsolutePositionWithoutInsetsExcludesPadding = 2,
    AbsolutePercentAgainstInnerSize = 4,
    MinSizeUndefinedInsteadOfAuto = 8,
    FlexFirstPassUsesRunningTotals = 16,
    All = 2147483647,
    Classic = 2147483646,
}

public enum YogaExperimentalFeature
{
    WebFlexBasis = 0,
    FixFlexBasisFitContent = 1,
}

public enum YogaGutter
{
    Column = 0,
    Row = 1,
    All = 2,
}

internal enum YogaLogLevel
{
    Error = 0,
    Warn = 1,
    Info = 2,
    Debug = 3,
    Verbose = 4,
    Fatal = 5,
}

internal enum YogaNodeType
{
    Default = 0,
    Text = 1,
}

/// <summary>
/// Internal sizing mode used by the algorithm, maps to/from MeasureMode.
/// </summary>
internal enum SizingMode
{
    StretchFit = 0,
    MaxContent = 1,
    FitContent = 2,
}
