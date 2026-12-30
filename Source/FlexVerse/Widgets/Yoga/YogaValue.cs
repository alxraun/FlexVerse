// parents: @.frostline/graph/m-flexbox.xml
// C# port of Meta's Yoga layout engine value helpers.
// Ported from yoga/YGValue.h, yoga/numeric/FloatOptional.h, yoga/numeric/Comparison.h,
// yoga/style/StyleLength.h, yoga/style/StyleSizeLength.h
// The public Length value type lives in Source/FlexVerse/Widgets/Yoga/Length.cs (root FlexVerse API).

#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse.Yoga;

namespace FlexVerse.Yoga;

/// <summary>
/// Float comparison and undefined-value utilities, ported from yoga/numeric/Comparison.h
/// and yoga/numeric/FloatOptional.h.
/// </summary>
internal static class YogaFloat
{
    private const float Epsilon = 0.0001f;

    public static bool IsUndefined(float value) => float.IsNaN(value);

    public static bool IsDefined(float value) => !float.IsNaN(value);

    /// <summary>
    /// Epsilon-based float comparison. Two undefined (NaN) values are considered equal.
    /// </summary>
    public static bool InexactEquals(float a, float b)
    {
        if (IsDefined(a) && IsDefined(b))
            return MathF.Abs(a - b) < Epsilon;
        return IsUndefined(a) && IsUndefined(b);
    }

    /// <summary>
    /// Returns the larger of two values, preferring defined values over undefined.
    /// </summary>
    public static float MaxOrDefined(float a, float b)
    {
        if (IsDefined(a) && IsDefined(b))
            return MathF.Max(a, b);
        return IsDefined(a) ? a : b;
    }

    /// <summary>
    /// Returns the smaller of two values, preferring defined values over undefined.
    /// </summary>
    public static float MinOrDefined(float a, float b)
    {
        if (IsDefined(a) && IsDefined(b))
            return MathF.Min(a, b);
        return IsDefined(a) ? a : b;
    }

    /// <summary>
    /// Unwrap a float value, returning the default if undefined (NaN).
    /// </summary>
    public static float UnwrapOrDefault(float value, float defaultValue = 0)
    {
        return IsDefined(value) ? value : defaultValue;
    }
}

/// <summary>
/// Extension methods for StyleLength-like operations on Length.
/// Ported from yoga/style/StyleLength.h
/// </summary>
internal static class LengthExtensions
{
    /// <summary>
    /// Resolve a Length against a reference length. Auto and Undefined resolve to NaN.
    /// </summary>
    public static float ResolveValue(this Length value, float referenceLength)
    {
        return value.Unit switch
        {
            Unit.Point => value.Value,
            Unit.Percent => value.Value * referenceLength / 100.0f,
            _ => float.NaN,
        };
    }

    /// <summary>
    /// For size lengths: also handles MaxContent, FitContent, Stretch keywords.
    /// </summary>
    public static bool IsMaxContent(this Length value) => value.Unit == Unit.MaxContent;

    public static bool IsFitContent(this Length value) => value.Unit == Unit.FitContent;

    public static bool IsStretch(this Length value) => value.Unit == Unit.Stretch;
}
