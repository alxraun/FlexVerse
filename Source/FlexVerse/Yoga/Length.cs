// parents: @.frostline/graph/m-flexbox.xml
// C# port of Meta's Yoga layout engine value types.
// Ported from yoga/YGValue.h, yoga/numeric/FloatOptional.h, yoga/numeric/Comparison.h,
// yoga/style/StyleLength.h, yoga/style/StyleSizeLength.h
// Renamed from Reactor's YogaValue into the root FlexVerse API.

#nullable enable
using System;

namespace FlexVerse;

/// <summary>
/// Represents a CSS-like length value with a unit (point, percent, auto, etc.).
/// </summary>
public readonly record struct Length(float Value, Unit Unit)
{
    public static readonly Length Auto = new(0, Unit.Auto);
    public static readonly Length Undefined = new(float.NaN, Unit.Undefined);
    public static readonly Length Zero = new(0, Unit.Point);

    public static Length Point(float v) => new(v, Unit.Point);

    public static Length Percent(float v) => new(v, Unit.Percent);

    public bool IsAuto => Unit == FlexVerse.Unit.Auto;
    public bool IsUndefined => Unit == FlexVerse.Unit.Undefined;
    public bool IsPoint => Unit == FlexVerse.Unit.Point;
    public bool IsPercent => Unit == FlexVerse.Unit.Percent;
    public bool IsDefined => Unit != FlexVerse.Unit.Undefined;

    /// <summary>
    /// Resolve a percentage value against a reference length. Returns NaN if not resolvable.
    /// </summary>
    public float Resolve(float referenceLength)
    {
        return Unit switch
        {
            FlexVerse.Unit.Point => Value,
            FlexVerse.Unit.Percent => Value * referenceLength / 100.0f,
            _ => float.NaN,
        };
    }
}
