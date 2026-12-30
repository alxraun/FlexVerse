// parents: @.frostline/graph/m-flexbox.xml
// C# port of Meta's Yoga layout engine FlexDirections utilities.
// Ported from yoga/algorithm/FlexDirections.h

#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse.Yoga;

namespace FlexVerse.Yoga;

/// <summary>
/// Direction-aware utility functions for resolving flex axes to physical edges.
/// </summary>
internal static class FlexDirectionHelper
{
    public static bool IsRow(FlexDirections flexDirection) =>
        flexDirection == FlexDirections.Row || flexDirection == FlexDirections.RowReverse;

    public static bool IsColumn(FlexDirections flexDirection) =>
        flexDirection == FlexDirections.Column || flexDirection == FlexDirections.ColumnReverse;

    /// <summary>Apply RTL transformation to flex direction.</summary>
    public static FlexDirections ResolveDirection(
        FlexDirections flexDirection,
        Directions direction
    )
    {
        if (direction == Directions.RTL)
        {
            if (flexDirection == FlexDirections.Row)
                return FlexDirections.RowReverse;
            if (flexDirection == FlexDirections.RowReverse)
                return FlexDirections.Row;
        }
        return flexDirection;
    }

    /// <summary>Get the perpendicular (cross) direction.</summary>
    public static FlexDirections ResolveCrossDirection(
        FlexDirections flexDirection,
        Directions direction
    ) =>
        IsColumn(flexDirection)
            ? ResolveDirection(FlexDirections.Row, direction)
            : FlexDirections.Column;

    /// <summary>Get the physical edge at the flex-start of an axis.</summary>
    public static YogaPhysicalEdge FlexStartEdge(FlexDirections flexDirection) =>
        flexDirection switch
        {
            FlexDirections.Column => YogaPhysicalEdge.Top,
            FlexDirections.ColumnReverse => YogaPhysicalEdge.Bottom,
            FlexDirections.Row => YogaPhysicalEdge.Left,
            FlexDirections.RowReverse => YogaPhysicalEdge.Right,
            _ => throw new ArgumentOutOfRangeException(nameof(flexDirection)),
        };

    /// <summary>Get the physical edge at the flex-end of an axis.</summary>
    public static YogaPhysicalEdge FlexEndEdge(FlexDirections flexDirection) =>
        flexDirection switch
        {
            FlexDirections.Column => YogaPhysicalEdge.Bottom,
            FlexDirections.ColumnReverse => YogaPhysicalEdge.Top,
            FlexDirections.Row => YogaPhysicalEdge.Right,
            FlexDirections.RowReverse => YogaPhysicalEdge.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(flexDirection)),
        };

    /// <summary>Get the inline-start edge (direction-aware).</summary>
    public static YogaPhysicalEdge InlineStartEdge(
        FlexDirections flexDirection,
        Directions direction
    )
    {
        if (IsRow(flexDirection))
            return direction == Directions.RTL ? YogaPhysicalEdge.Right : YogaPhysicalEdge.Left;
        return YogaPhysicalEdge.Top;
    }

    /// <summary>Get the inline-end edge (direction-aware).</summary>
    public static YogaPhysicalEdge InlineEndEdge(FlexDirections flexDirection, Directions direction)
    {
        if (IsRow(flexDirection))
            return direction == Directions.RTL ? YogaPhysicalEdge.Left : YogaPhysicalEdge.Right;
        return YogaPhysicalEdge.Bottom;
    }

    /// <summary>Get the dimension (Width or Height) for a flex direction.</summary>
    public static YogaDimension Dimension(FlexDirections flexDirection) =>
        flexDirection switch
        {
            FlexDirections.Column => YogaDimension.Height,
            FlexDirections.ColumnReverse => YogaDimension.Height,
            FlexDirections.Row => YogaDimension.Width,
            FlexDirections.RowReverse => YogaDimension.Width,
            _ => throw new ArgumentOutOfRangeException(nameof(flexDirection)),
        };
}
