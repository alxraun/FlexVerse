// parents: @.frostline/graph/m-flexbox.xml
// C# port of Meta's Yoga layout engine Style.
// Ported from yoga/style/Style.h
// Simplifies C++ StyleValuePool to plain fields (memory compaction less important in managed code).

#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using FlexVerse.Yoga;

namespace FlexVerse.Yoga;

/// <summary>
/// Stores all CSS-like style properties for a YogaNode.
/// Simplified from C++ version: replaces StyleValuePool with direct fields.
/// </summary>
/// <remarks>
/// NOTE: CSS Grid properties (gridTemplateColumns, gridTemplateRows, gridAutoColumns,
/// gridAutoRows, gridColumnStart/End, gridRowStart/End) present in the C++ Yoga
/// implementation are intentionally omitted — grid layout is not yet supported in
/// this C# port.
/// </remarks>
internal sealed class YogaStyle
{
    public const float DefaultFlexGrow = 0.0f;
    public const float DefaultFlexShrink = 0.0f;
    public const float WebDefaultFlexShrink = 1.0f;

    // Enum properties
    public Directions Direction = Directions.Inherit;
    public FlexDirections FlexDirection = FlexDirections.Column;
    public Justify JustifyContent = Justify.FlexStart;
    public Justify JustifyItems = Justify.Stretch;
    public Justify JustifySelf = Justify.Auto;
    public Align AlignContent = Align.FlexStart;
    public Align AlignItems = Align.Stretch;
    public Align AlignSelf = Align.Auto;
    public PositionTypes PositionType = PositionTypes.Relative;
    public Wrap FlexWrap = Wrap.NoWrap;
    public Overflows Overflow = Overflows.Visible;
    public Displays Display = Displays.Flex;
    public YogaBoxSizing BoxSizing = YogaBoxSizing.BorderBox;

    // Flex properties (NaN = undefined)
    public float Flex = float.NaN;
    public float FlexGrow = float.NaN;
    public float FlexShrink = float.NaN;
    public Length FlexBasis = Length.Auto;

    // Edge / gutter / dimension values are stored inline (see #143 InlineArray
    // structs at the bottom of this file) instead of 8 separate Length[]
    // arrays. Exposed as ref-returning properties so existing indexer reads and
    // writes (style.Margin[i], style.Position[i] = v) keep working unchanged.
    private EdgeValues _margin;
    private EdgeValues _position;
    private EdgeValues _padding;
    private EdgeValues _border;
    private GutterValues _gap; // Column=0, Row=1, All=2
    private DimensionValues _dimensions; // Width=0, Height=1
    private DimensionValues _minDimensions;
    private DimensionValues _maxDimensions;

    // Edge-indexed values (indexed by Edge: Left=0..All=8)
    public ref EdgeValues Margin => ref _margin;
    public ref EdgeValues Position => ref _position;
    public ref EdgeValues Padding => ref _padding;
    public ref EdgeValues Border => ref _border;

    // Gutter-indexed values (Column=0, Row=1, All=2)
    public ref GutterValues Gap => ref _gap;

    // Dimension-indexed values (Width=0, Height=1)
    public ref DimensionValues Dimensions => ref _dimensions;
    public ref DimensionValues MinDimensions => ref _minDimensions;
    public ref DimensionValues MaxDimensions => ref _maxDimensions;

    public YogaStyle()
    {
        // Explicitly seed the inline buffers to match the historic array
        // initializers. default(Length) is (0, Undefined) — NOT the
        // (NaN, Undefined) sentinel — so leaving them zero-initialized would
        // subtly change == and Resolve() behavior. Dimensions default to Auto.
        for (int i = 0; i < 9; i++)
        {
            _margin[i] = Length.Undefined;
            _position[i] = Length.Undefined;
            _padding[i] = Length.Undefined;
            _border[i] = Length.Undefined;
        }
        _gap[0] = Length.Undefined;
        _gap[1] = Length.Undefined;
        _gap[2] = Length.Undefined;
        _dimensions[0] = Length.Auto;
        _dimensions[1] = Length.Auto;
        _minDimensions[0] = Length.Undefined;
        _minDimensions[1] = Length.Undefined;
        _maxDimensions[0] = Length.Undefined;
        _maxDimensions[1] = Length.Undefined;
    }

    // Upstream facebook/yoga#2042: percentage margins and paddings resolve
    // against the owner's width on both axes, and a percentage size or size
    // bound against the owner's size on its own axis.
    public bool ResolvesAgainstOwnerWidth()
    {
        for (int i = 0; i < 9; i++)
        {
            if (_margin[i].IsPercent || _padding[i].IsPercent)
                return true;
        }
        return _dimensions[(int)YogaDimension.Width].IsPercent
            || _minDimensions[(int)YogaDimension.Width].IsPercent
            || _maxDimensions[(int)YogaDimension.Width].IsPercent;
    }

    public bool ResolvesAgainstOwnerHeight() =>
        _dimensions[(int)YogaDimension.Height].IsPercent
        || _minDimensions[(int)YogaDimension.Height].IsPercent
        || _maxDimensions[(int)YogaDimension.Height].IsPercent;

    // Aspect ratio (NaN = undefined)
    private float _aspectRatio = float.NaN;
    public float AspectRatio
    {
        get => _aspectRatio;
        set
        {
            // SECURITY (TASK-083): aspect ratio must be a positive finite
            // number. Negatives produce negative computed dimensions; ±∞
            // propagates into Arrange and crashes WinUI. NaN is the
            // intentional "undefined" sentinel and is allowed.
            if (!float.IsNaN(value))
            {
                if (value <= 0 || float.IsInfinity(value))
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        $"AspectRatio must be a positive finite number or NaN; got {value}."
                    );
            }
            _aspectRatio = value;
        }
    }

    // ── Edge computation (resolves Start/End/Horizontal/Vertical/All fallbacks) ──

    public Length ComputeColumnGap()
    {
        var col = _gap[(int)YogaGutter.Column];
        return col.IsDefined ? col : _gap[(int)YogaGutter.All];
    }

    public Length ComputeRowGap()
    {
        var row = _gap[(int)YogaGutter.Row];
        return row.IsDefined ? row : _gap[(int)YogaGutter.All];
    }

    /// <summary>Resolve the left edge value considering Start/End/Left/Horizontal/All fallbacks.</summary>
    private static Length ComputeLeftEdge(ReadOnlySpan<Length> edges, Directions layoutDirection)
    {
        if (layoutDirection == Directions.LTR && edges[(int)Edge.Start].IsDefined)
            return edges[(int)Edge.Start];
        if (layoutDirection == Directions.RTL && edges[(int)Edge.End].IsDefined)
            return edges[(int)Edge.End];
        if (edges[(int)Edge.Left].IsDefined)
            return edges[(int)Edge.Left];
        if (edges[(int)Edge.Horizontal].IsDefined)
            return edges[(int)Edge.Horizontal];
        return edges[(int)Edge.All];
    }

    private static Length ComputeTopEdge(ReadOnlySpan<Length> edges)
    {
        if (edges[(int)Edge.Top].IsDefined)
            return edges[(int)Edge.Top];
        if (edges[(int)Edge.Vertical].IsDefined)
            return edges[(int)Edge.Vertical];
        return edges[(int)Edge.All];
    }

    private static Length ComputeRightEdge(ReadOnlySpan<Length> edges, Directions layoutDirection)
    {
        if (layoutDirection == Directions.LTR && edges[(int)Edge.End].IsDefined)
            return edges[(int)Edge.End];
        if (layoutDirection == Directions.RTL && edges[(int)Edge.Start].IsDefined)
            return edges[(int)Edge.Start];
        if (edges[(int)Edge.Right].IsDefined)
            return edges[(int)Edge.Right];
        if (edges[(int)Edge.Horizontal].IsDefined)
            return edges[(int)Edge.Horizontal];
        return edges[(int)Edge.All];
    }

    private static Length ComputeBottomEdge(ReadOnlySpan<Length> edges)
    {
        if (edges[(int)Edge.Bottom].IsDefined)
            return edges[(int)Edge.Bottom];
        if (edges[(int)Edge.Vertical].IsDefined)
            return edges[(int)Edge.Vertical];
        return edges[(int)Edge.All];
    }

    private static Length ComputeEdge(
        ReadOnlySpan<Length> edges,
        YogaPhysicalEdge edge,
        Directions direction
    )
    {
        return edge switch
        {
            YogaPhysicalEdge.Left => ComputeLeftEdge(edges, direction),
            YogaPhysicalEdge.Top => ComputeTopEdge(edges),
            YogaPhysicalEdge.Right => ComputeRightEdge(edges, direction),
            YogaPhysicalEdge.Bottom => ComputeBottomEdge(edges),
            _ => Length.Undefined,
        };
    }

    // ── Position queries ──

    public Length ComputePosition(YogaPhysicalEdge edge, Directions direction) =>
        ComputeEdge(_position, edge, direction);

    public Length ComputeMargin(YogaPhysicalEdge edge, Directions direction) =>
        ComputeEdge(_margin, edge, direction);

    public Length ComputePadding(YogaPhysicalEdge edge, Directions direction) =>
        ComputeEdge(_padding, edge, direction);

    public Length ComputeBorder(YogaPhysicalEdge edge, Directions direction) =>
        ComputeEdge(_border, edge, direction);

    // ── Inset queries ──

    public bool HorizontalInsetsDefined =>
        _position[(int)Edge.Left].IsDefined
        || _position[(int)Edge.Right].IsDefined
        || _position[(int)Edge.All].IsDefined
        || _position[(int)Edge.Horizontal].IsDefined
        || _position[(int)Edge.Start].IsDefined
        || _position[(int)Edge.End].IsDefined;

    public bool VerticalInsetsDefined =>
        _position[(int)Edge.Top].IsDefined
        || _position[(int)Edge.Bottom].IsDefined
        || _position[(int)Edge.All].IsDefined
        || _position[(int)Edge.Vertical].IsDefined;

    // ── Flex-direction-aware computed values ──

    public bool IsFlexStartPositionDefined(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.FlexStartEdge(axis), direction).IsDefined;

    public bool IsFlexStartPositionAuto(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.FlexStartEdge(axis), direction).IsAuto;

    public bool IsInlineStartPositionDefined(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.InlineStartEdge(axis, direction), direction).IsDefined;

    public bool IsInlineStartPositionAuto(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.InlineStartEdge(axis, direction), direction).IsAuto;

    public bool IsFlexEndPositionDefined(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.FlexEndEdge(axis), direction).IsDefined;

    public bool IsFlexEndPositionAuto(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.FlexEndEdge(axis), direction).IsAuto;

    public bool IsInlineEndPositionDefined(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.InlineEndEdge(axis, direction), direction).IsDefined;

    public bool IsInlineEndPositionAuto(FlexDirections axis, Directions direction) =>
        ComputePosition(FlexDirectionHelper.InlineEndEdge(axis, direction), direction).IsAuto;

    // ── Computed position values ──

    public float ComputeFlexStartPosition(
        FlexDirections axis,
        Directions direction,
        float axisSize
    ) =>
        YogaFloat.UnwrapOrDefault(
            ComputePosition(FlexDirectionHelper.FlexStartEdge(axis), direction).Resolve(axisSize)
        );

    public float ComputeInlineStartPosition(
        FlexDirections axis,
        Directions direction,
        float axisSize
    ) =>
        YogaFloat.UnwrapOrDefault(
            ComputePosition(FlexDirectionHelper.InlineStartEdge(axis, direction), direction)
                .Resolve(axisSize)
        );

    public float ComputeFlexEndPosition(
        FlexDirections axis,
        Directions direction,
        float axisSize
    ) =>
        YogaFloat.UnwrapOrDefault(
            ComputePosition(FlexDirectionHelper.FlexEndEdge(axis), direction).Resolve(axisSize)
        );

    public float ComputeInlineEndPosition(
        FlexDirections axis,
        Directions direction,
        float axisSize
    ) =>
        YogaFloat.UnwrapOrDefault(
            ComputePosition(FlexDirectionHelper.InlineEndEdge(axis, direction), direction)
                .Resolve(axisSize)
        );

    // ── Computed margin values ──

    public float ComputeFlexStartMargin(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        YogaFloat.UnwrapOrDefault(
            ComputeMargin(FlexDirectionHelper.FlexStartEdge(axis), direction).Resolve(widthSize)
        );

    public float ComputeInlineStartMargin(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        YogaFloat.UnwrapOrDefault(
            ComputeMargin(FlexDirectionHelper.InlineStartEdge(axis, direction), direction)
                .Resolve(widthSize)
        );

    public float ComputeFlexEndMargin(FlexDirections axis, Directions direction, float widthSize) =>
        YogaFloat.UnwrapOrDefault(
            ComputeMargin(FlexDirectionHelper.FlexEndEdge(axis), direction).Resolve(widthSize)
        );

    public float ComputeInlineEndMargin(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        YogaFloat.UnwrapOrDefault(
            ComputeMargin(FlexDirectionHelper.InlineEndEdge(axis, direction), direction)
                .Resolve(widthSize)
        );

    // ── Computed border values (clamped to >= 0) ──

    public float ComputeFlexStartBorder(FlexDirections axis, Directions direction) =>
        YogaFloat.MaxOrDefined(
            ComputeBorder(FlexDirectionHelper.FlexStartEdge(axis), direction).Resolve(0),
            0
        );

    public float ComputeInlineStartBorder(FlexDirections axis, Directions direction) =>
        YogaFloat.MaxOrDefined(
            ComputeBorder(FlexDirectionHelper.InlineStartEdge(axis, direction), direction)
                .Resolve(0),
            0
        );

    public float ComputeFlexEndBorder(FlexDirections axis, Directions direction) =>
        YogaFloat.MaxOrDefined(
            ComputeBorder(FlexDirectionHelper.FlexEndEdge(axis), direction).Resolve(0),
            0
        );

    public float ComputeInlineEndBorder(FlexDirections axis, Directions direction) =>
        YogaFloat.MaxOrDefined(
            ComputeBorder(FlexDirectionHelper.InlineEndEdge(axis, direction), direction).Resolve(0),
            0
        );

    // ── Computed padding values (clamped to >= 0) ──

    public float ComputeFlexStartPadding(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        YogaFloat.MaxOrDefined(
            ComputePadding(FlexDirectionHelper.FlexStartEdge(axis), direction).Resolve(widthSize),
            0
        );

    public float ComputeInlineStartPadding(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        YogaFloat.MaxOrDefined(
            ComputePadding(FlexDirectionHelper.InlineStartEdge(axis, direction), direction)
                .Resolve(widthSize),
            0
        );

    public float ComputeFlexEndPadding(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        YogaFloat.MaxOrDefined(
            ComputePadding(FlexDirectionHelper.FlexEndEdge(axis), direction).Resolve(widthSize),
            0
        );

    public float ComputeInlineEndPadding(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        YogaFloat.MaxOrDefined(
            ComputePadding(FlexDirectionHelper.InlineEndEdge(axis, direction), direction)
                .Resolve(widthSize),
            0
        );

    // ── Combined padding + border ──

    public float ComputeInlineStartPaddingAndBorder(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        ComputeInlineStartPadding(axis, direction, widthSize)
        + ComputeInlineStartBorder(axis, direction);

    public float ComputeFlexStartPaddingAndBorder(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        ComputeFlexStartPadding(axis, direction, widthSize)
        + ComputeFlexStartBorder(axis, direction);

    public float ComputeInlineEndPaddingAndBorder(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) =>
        ComputeInlineEndPadding(axis, direction, widthSize)
        + ComputeInlineEndBorder(axis, direction);

    public float ComputeFlexEndPaddingAndBorder(
        FlexDirections axis,
        Directions direction,
        float widthSize
    ) => ComputeFlexEndPadding(axis, direction, widthSize) + ComputeFlexEndBorder(axis, direction);

    public float ComputePaddingAndBorderForDimension(
        Directions direction,
        YogaDimension dimension,
        float widthSize
    )
    {
        var flexDir = dimension == YogaDimension.Width ? FlexDirections.Row : FlexDirections.Column;
        return ComputeFlexStartPaddingAndBorder(flexDir, direction, widthSize)
            + ComputeFlexEndPaddingAndBorder(flexDir, direction, widthSize);
    }

    public float ComputeBorderForAxis(FlexDirections axis) =>
        ComputeInlineStartBorder(axis, Directions.LTR)
        + ComputeInlineEndBorder(axis, Directions.LTR);

    public float ComputeMarginForAxis(FlexDirections axis, float widthSize) =>
        ComputeInlineStartMargin(axis, Directions.LTR, widthSize)
        + ComputeInlineEndMargin(axis, Directions.LTR, widthSize);

    public float ComputeGapForAxis(FlexDirections axis, float ownerSize)
    {
        var gap = FlexDirectionHelper.IsRow(axis) ? ComputeColumnGap() : ComputeRowGap();
        return YogaFloat.MaxOrDefined(gap.Resolve(ownerSize), 0);
    }

    // ── Auto margin queries ──

    public bool FlexStartMarginIsAuto(FlexDirections axis, Directions direction) =>
        ComputeMargin(FlexDirectionHelper.FlexStartEdge(axis), direction).IsAuto;

    public bool FlexEndMarginIsAuto(FlexDirections axis, Directions direction) =>
        ComputeMargin(FlexDirectionHelper.FlexEndEdge(axis), direction).IsAuto;

    public bool InlineStartMarginIsAuto(FlexDirections axis, Directions direction) =>
        ComputeMargin(FlexDirectionHelper.InlineStartEdge(axis, direction), direction).IsAuto;

    public bool InlineEndMarginIsAuto(FlexDirections axis, Directions direction) =>
        ComputeMargin(FlexDirectionHelper.InlineEndEdge(axis, direction), direction).IsAuto;

    // ── Resolved min/max dimensions (accounting for box-sizing) ──

    public float ResolvedMinDimension(
        Directions direction,
        YogaDimension axis,
        float referenceLength,
        float ownerWidth
    )
    {
        float value = _minDimensions[(int)axis].Resolve(referenceLength);
        if (BoxSizing == YogaBoxSizing.BorderBox)
            return value;

        // Match C++ FloatOptional addition: always add padding+border in content-box mode,
        // even when value is undefined — the padding+border itself forms a minimum.
        float paddingAndBorder = ComputePaddingAndBorderForDimension(direction, axis, ownerWidth);
        float pb = YogaFloat.IsDefined(paddingAndBorder) ? paddingAndBorder : 0;
        return value + pb;
    }

    public float ResolvedMaxDimension(
        Directions direction,
        YogaDimension axis,
        float referenceLength,
        float ownerWidth
    )
    {
        float value = _maxDimensions[(int)axis].Resolve(referenceLength);
        if (BoxSizing == YogaBoxSizing.BorderBox)
            return value;

        // Match C++ FloatOptional addition: always add padding+border in content-box mode.
        float paddingAndBorder = ComputePaddingAndBorderForDimension(direction, axis, ownerWidth);
        float pb = YogaFloat.IsDefined(paddingAndBorder) ? paddingAndBorder : 0;
        return value + pb;
    }
}

// AI-HINT (perf #143): fixed-size inline value buffers embedded directly in the
// YogaStyle heap object. These replace 8 separate Length[] arrays per node —
// for a ~200-node tree that removes ~1600 GC objects (a dominant Yoga memory
// regression vs the C++ original, which uses inline members). InlineArray is a
// first-class C# 12 feature: indexing is compiler-generated and fully AOT/trim
// safe (no reflection, no Unsafe). Each struct has exactly one instance field,
// as InlineArray requires. They are explicitly initialized in the YogaStyle
// constructor (default(Length) is (0, Undefined), not the (NaN, Undefined)
// sentinel — and dimensions default to Auto), so == and Resolve() semantics
// stay byte-identical to the previous arrays.

/// <summary>Edge-indexed inline buffer (Edge: Left=0 .. All=8).</summary>
[global::System.Runtime.CompilerServices.InlineArray(9)]
internal struct EdgeValues
{
    private Length _element0;
}

/// <summary>Gutter-indexed inline buffer (Column=0, Row=1, All=2).</summary>
[global::System.Runtime.CompilerServices.InlineArray(3)]
internal struct GutterValues
{
    private Length _element0;
}

/// <summary>Dimension-indexed inline buffer (Width=0, Height=1).</summary>
[global::System.Runtime.CompilerServices.InlineArray(2)]
internal struct DimensionValues
{
    private Length _element0;
}
