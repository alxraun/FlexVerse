// parents: @.frostline/graph/m-flexbox.xml
// Public flex layout enums, originally from Meta's Yoga via microsoft-ui-reactor.
// Renamed from Reactor's enums into the root FlexVerse API:
// FlexAlign->Align, FlexJustify->Justify, FlexDirection->FlexDirections,
// FlexLayoutDirection->Directions, FlexPositionType->PositionTypes,
// FlexWrap->Wrap, YogaDisplay->Displays, YogaOverflow->Overflows,
// YogaEdge->Edge, YogaMeasureMode->MeasureMode, YogaUnit->Unit.

namespace FlexVerse
{
    public enum Align
    {
        Auto = 0,
        FlexStart = 1,
        Center = 2,
        FlexEnd = 3,
        Stretch = 4,
        Baseline = 5,
        SpaceBetween = 6,
        SpaceAround = 7,
        SpaceEvenly = 8,
        Start = 9,
        End = 10,
    }

    public enum FlexDirections
    {
        Column = 0,
        ColumnReverse = 1,
        Row = 2,
        RowReverse = 3,
    }

    public enum Justify
    {
        Auto = 0,
        FlexStart = 1,
        Center = 2,
        FlexEnd = 3,
        SpaceBetween = 4,
        SpaceAround = 5,
        SpaceEvenly = 6,
        Stretch = 7,
        Start = 8,
        End = 9,
    }

    public enum Directions
    {
        Inherit = 0,
        LTR = 1,
        RTL = 2,
    }

    public enum PositionTypes
    {
        Static = 0,
        Relative = 1,
        Absolute = 2,
    }

    public enum Wrap
    {
        NoWrap = 0,
        Wrap = 1,
        WrapReverse = 2,
    }

    public enum Displays
    {
        Flex = 0,
        None = 1,
        Contents = 2,

        /// <summary>
        /// Retained for numeric compatibility with Yoga.
        /// Grid layout is not supported; setting this value on a layout node throws
        /// <see cref="System.NotSupportedException"/>.
        /// </summary>
        [System.Obsolete("Grid layout is not supported.", error: true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        Grid = 3,
    }

    public enum Overflows
    {
        Visible = 0,
        Hidden = 1,
        Scroll = 2,
    }

    public enum Edge
    {
        Left = 0,
        Top = 1,
        Right = 2,
        Bottom = 3,
        Start = 4,
        End = 5,
        Horizontal = 6,
        Vertical = 7,
        All = 8,
    }

    public enum MeasureMode
    {
        Undefined = 0,
        Exactly = 1,
        AtMost = 2,
    }

    public enum Unit
    {
        Undefined = 0,
        Point = 1,
        Percent = 2,
        Auto = 3,
        MaxContent = 4,
        FitContent = 5,
        Stretch = 6,
    }
}
