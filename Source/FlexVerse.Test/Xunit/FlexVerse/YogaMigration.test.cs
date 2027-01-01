// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using FlexVerse;
using FlexVerse.Yoga;
using UnityEngine;
using Xunit;

namespace FlexVerse.Test
{
    public class YogaMigrationTests
    {
        private sealed class Probe : Widget
        {
            public override Widget Clone()
            {
                var clone = new Probe();
                clone.CloneMembersFromDefinition(this);
                return clone;
            }
        }

        private static readonly Rect Bounds = new(0, 0, 400, 300);

        private static void AssertNode(Action<Probe> configure, Action<YogaNode> assert)
        {
            var engine = new WidgetEngine();
            var definition = new Probe();
            configure(definition);
            try
            {
                engine.ProcessUI(definition, Bounds);
                var instance = engine.GetRoot();
                Assert.NotNull(instance);
                var node = engine.GetNode(instance);
                Assert.NotNull(node);
                assert(node);
            }
            finally
            {
                engine.Shutdown();
            }
        }

        [Fact]
        public void NativeEnumValues_ArePreserved()
        {
            Assert.Equal(0, (int)Align.Auto);
            Assert.Equal(1, (int)Align.FlexStart);
            Assert.Equal(2, (int)Align.Center);
            Assert.Equal(3, (int)Align.FlexEnd);
            Assert.Equal(4, (int)Align.Stretch);
            Assert.Equal(5, (int)Align.Baseline);
            Assert.Equal(6, (int)Align.SpaceBetween);
            Assert.Equal(7, (int)Align.SpaceAround);
            Assert.Equal(8, (int)Align.SpaceEvenly);
            Assert.Equal(9, (int)Align.Start);
            Assert.Equal(10, (int)Align.End);

            Assert.Equal(0, (int)Justify.Auto);
            Assert.Equal(1, (int)Justify.FlexStart);
            Assert.Equal(2, (int)Justify.Center);
            Assert.Equal(3, (int)Justify.FlexEnd);
            Assert.Equal(4, (int)Justify.SpaceBetween);
            Assert.Equal(5, (int)Justify.SpaceAround);
            Assert.Equal(6, (int)Justify.SpaceEvenly);
            Assert.Equal(7, (int)Justify.Stretch);
            Assert.Equal(8, (int)Justify.Start);
            Assert.Equal(9, (int)Justify.End);

            Assert.Equal(0, (int)PositionTypes.Static);
            Assert.Equal(1, (int)PositionTypes.Relative);
            Assert.Equal(2, (int)PositionTypes.Absolute);

            Assert.Equal(0, (int)Directions.Inherit);
            Assert.Equal(1, (int)Directions.LTR);
            Assert.Equal(2, (int)Directions.RTL);

            Assert.Equal(0, (int)Displays.Flex);
            Assert.Equal(1, (int)Displays.None);
            Assert.Equal(2, (int)Displays.Contents);
            Assert.Equal(3, (int)Enum.Parse<Displays>("Grid"));

            Assert.Equal(0, (int)Overflows.Visible);
            Assert.Equal(1, (int)Overflows.Hidden);
            Assert.Equal(2, (int)Overflows.Scroll);

            Assert.Equal(0, (int)FlexDirections.Column);
            Assert.Equal(1, (int)FlexDirections.ColumnReverse);
            Assert.Equal(2, (int)FlexDirections.Row);
            Assert.Equal(3, (int)FlexDirections.RowReverse);

            Assert.Equal(0, (int)Wrap.NoWrap);
            Assert.Equal(1, (int)Wrap.Wrap);
            Assert.Equal(2, (int)Wrap.WrapReverse);

            Assert.Equal(0, (int)Edge.Left);
            Assert.Equal(8, (int)Edge.All);

            Assert.Equal(0, (int)MeasureMode.Undefined);
            Assert.Equal(1, (int)MeasureMode.Exactly);
            Assert.Equal(2, (int)MeasureMode.AtMost);

            Assert.Equal(0, (int)Unit.Undefined);
            Assert.Equal(1, (int)Unit.Point);
            Assert.Equal(2, (int)Unit.Percent);
            Assert.Equal(3, (int)Unit.Auto);
            Assert.Equal(4, (int)Unit.MaxContent);
            Assert.Equal(5, (int)Unit.FitContent);
            Assert.Equal(6, (int)Unit.Stretch);
        }

        [Fact]
        public void Length_PreservesPointPercentSyntaxAndNativeSemantics()
        {
            Assert.Equal(new Length(10f, Unit.Point), 10f.Point());
            Assert.Equal(new Length(10f, Unit.Point), 10.Point());
            Assert.Equal(new Length(50f, Unit.Percent), 50f.Percent());
            Assert.Equal(new Length(50f, Unit.Percent), 50.Percent());
            Assert.Equal(0f, Length.Auto.Value);
            Assert.Equal(Unit.Auto, Length.Auto.Unit);
            Assert.True(float.IsNaN(Length.Undefined.Value));
            Assert.Equal(Unit.Undefined, Length.Undefined.Unit);
            Assert.Equal(10f, Length.Point(10f).Value);
            Assert.Equal(Unit.Percent, Length.Percent(10f).Unit);
            Assert.Equal(5f, Length.Percent(50f).Resolve(10f));
            Assert.True(Length.Undefined.IsUndefined);
            Assert.True(Length.Point(1f).IsPoint);
            Assert.True(Length.Percent(1f).IsPercent);
            Assert.True(Length.Auto.IsAuto);
        }

        [Fact]
        public void Direction_AssignsDirectly()
        {
            foreach (var value in new[]
            {
                Directions.Inherit,
                Directions.LTR,
                Directions.RTL,
            })
            {
                AssertNode(w => w.Direction = value, n => Assert.Equal(value, n.Direction));
            }
        }

        [Fact]
        public void FlexDirection_AssignsDirectly()
        {
            foreach (var value in new[]
            {
                FlexDirections.Column,
                FlexDirections.ColumnReverse,
                FlexDirections.Row,
                FlexDirections.RowReverse,
            })
            {
                AssertNode(w => w.FlexDirection = value, n => Assert.Equal(value, n.FlexDirection));
            }
        }

        [Fact]
        public void Align_AssignsDirectlyForAllAlignSlots()
        {
            foreach (var value in new[]
            {
                Align.Auto,
                Align.FlexStart,
                Align.Center,
                Align.FlexEnd,
                Align.Stretch,
                Align.Baseline,
                Align.SpaceBetween,
                Align.SpaceAround,
                Align.SpaceEvenly,
                Align.Start,
                Align.End,
            })
            {
                AssertNode(w => w.AlignItems = value, n => Assert.Equal(value, n.AlignItems));
                AssertNode(w => w.AlignSelf = value, n => Assert.Equal(value, n.AlignSelf));
                AssertNode(w => w.AlignContent = value, n => Assert.Equal(value, n.AlignContent));
            }
        }

        [Fact]
        public void JustifyContent_AssignsDirectly()
        {
            foreach (var value in new[]
            {
                Justify.Auto,
                Justify.FlexStart,
                Justify.Center,
                Justify.FlexEnd,
                Justify.SpaceBetween,
                Justify.SpaceAround,
                Justify.SpaceEvenly,
                Justify.Stretch,
                Justify.Start,
                Justify.End,
            })
            {
                AssertNode(
                    w => w.JustifyContent = value,
                    n => Assert.Equal(value, n.JustifyContent)
                );
            }
        }

        [Fact]
        public void FlexWrap_Overflow_Display_PositionType_AssignDirectly()
        {
            foreach (var value in new[] { Wrap.NoWrap, Wrap.Wrap, Wrap.WrapReverse })
            {
                AssertNode(w => w.FlexWrap = value, n => Assert.Equal(value, n.FlexWrap));
            }

            foreach (
                var value in new[] { Overflows.Visible, Overflows.Hidden, Overflows.Scroll }
            )
            {
                AssertNode(w => w.Overflow = value, n => Assert.Equal(value, n.Overflow));
            }

            foreach (var value in new[] { Displays.Flex, Displays.None })
            {
                AssertNode(w => w.Display = value, n => Assert.Equal(value, n.Display));
            }

            foreach (
                var value in new[]
                {
                    PositionTypes.Static,
                    PositionTypes.Relative,
                    PositionTypes.Absolute,
                }
            )
            {
                AssertNode(
                    w => w.PositionType = value,
                    n => Assert.Equal(value, n.PositionType)
                );
            }
        }

        [Fact]
        public void DisplaysGrid_IsObsoleteErrorAndHiddenFromEditorBrowsing()
        {
            var field = typeof(Displays).GetField("Grid");
            Assert.NotNull(field);

            var obsolete = field!.GetCustomAttribute<ObsoleteAttribute>();
            Assert.NotNull(obsolete);
            Assert.True(obsolete!.IsError);

            var editorBrowsable = field.GetCustomAttribute<EditorBrowsableAttribute>();
            Assert.NotNull(editorBrowsable);
            Assert.Equal(EditorBrowsableState.Never, editorBrowsable!.State);
        }

        [Fact]
        public void YogaNode_DisplayGridValue_ThrowsNotSupportedException()
        {
            var node = new YogaNode();

            var exception = Assert.Throws<NotSupportedException>(
                () => node.Display = (Displays)3
            );

            Assert.Contains("Grid", exception.Message, StringComparison.Ordinal);
            Assert.Equal(Displays.Flex, node.Display);
        }

        [Fact]
        public void Widget_DisplayGridValue_ThrowsNotSupportedException()
        {
            var engine = new WidgetEngine();
            var definition = new Probe { Display = (Displays)3 };
            try
            {
                Assert.Throws<NotSupportedException>(
                    () => engine.ProcessUI(definition, Bounds)
                );
            }
            finally
            {
                engine.Shutdown();
            }
        }

        [Fact]
        public void ScalarStyleProps_AssignDirectly()
        {
            AssertNode(
                w =>
                {
                    w.FlexGrow = 2.5f;
                    w.FlexShrink = 3.25f;
                    w.AspectRatio = 1.5f;
                },
                n =>
                {
                    Assert.Equal(2.5f, n.FlexGrow);
                    Assert.Equal(3.25f, n.FlexShrink);
                    Assert.Equal(1.5f, n.AspectRatio);
                }
            );
        }

        [Theory]
        [InlineData(Unit.Point)]
        [InlineData(Unit.Percent)]
        [InlineData(Unit.Auto)]
        [InlineData(Unit.Undefined)]
        public void WidthAndHeight_NormalizeUndefinedToAuto(Unit unit)
        {
            var length = new Length(12.5f, unit);
            var expectedUnit = unit == Unit.Undefined ? Unit.Auto : unit;
            AssertNode(
                w =>
                {
                    w.Width = length;
                    w.Height = length;
                },
                n =>
                {
                    Assert.Equal(expectedUnit, n.Width.Unit);
                    Assert.Equal(expectedUnit, n.Height.Unit);
                    if (unit is Unit.Point or Unit.Percent)
                    {
                        Assert.Equal(12.5f, n.Width.Value);
                        Assert.Equal(12.5f, n.Height.Value);
                    }
                }
            );
        }

        [Theory]
        [InlineData(Unit.Point)]
        [InlineData(Unit.Percent)]
        [InlineData(Unit.Auto)]
        [InlineData(Unit.Undefined)]
        public void MinMaxDimensions_PreserveOnlyPointAndPercent(Unit unit)
        {
            var length = new Length(12.5f, unit);
            var expectedUnit = unit is Unit.Point or Unit.Percent ? unit : Unit.Undefined;
            AssertNode(
                w =>
                {
                    w.MinWidth = length;
                    w.MinHeight = length;
                    w.MaxWidth = length;
                    w.MaxHeight = length;
                },
                n =>
                {
                    foreach (
                        var actual in new[] { n.MinWidth, n.MinHeight, n.MaxWidth, n.MaxHeight }
                    )
                    {
                        Assert.Equal(expectedUnit, actual.Unit);
                        if (unit is Unit.Point or Unit.Percent)
                            Assert.Equal(12.5f, actual.Value);
                    }
                }
            );
        }

        [Theory]
        [InlineData(Unit.Point)]
        [InlineData(Unit.Percent)]
        [InlineData(Unit.Auto)]
        [InlineData(Unit.Undefined)]
        public void FlexBasis_NormalizesUndefinedToAuto(Unit unit)
        {
            var length = new Length(12.5f, unit);
            var expectedUnit = unit == Unit.Undefined ? Unit.Auto : unit;
            AssertNode(
                w => w.FlexBasis = length,
                n =>
                {
                    Assert.Equal(expectedUnit, n.FlexBasis.Unit);
                    if (unit is Unit.Point or Unit.Percent)
                        Assert.Equal(12.5f, n.FlexBasis.Value);
                }
            );
        }

        [Theory]
        [InlineData(Unit.Point)]
        [InlineData(Unit.Percent)]
        [InlineData(Unit.Auto)]
        [InlineData(Unit.Undefined)]
        public void Margin_Padding_Position_PreserveUnitSemantics(Unit unit)
        {
            var length = new Length(12.5f, unit);
            AssertNode(
                w =>
                {
                    w.MarginLeft = length;
                    w.PaddingLeft = length;
                    w.PositionLeft = length;
                },
                n =>
                {
                    var margin = n.Style.Margin[(int)Edge.Left];
                    Assert.Equal(unit, margin.Unit);
                    var expectedNonAutoUnit =
                        unit is Unit.Point or Unit.Percent ? unit : Unit.Undefined;
                    var padding = n.Style.Padding[(int)Edge.Left];
                    Assert.Equal(expectedNonAutoUnit, padding.Unit);
                    var position = n.Style.Position[(int)Edge.Left];
                    Assert.Equal(expectedNonAutoUnit, position.Unit);
                    if (unit is Unit.Point or Unit.Percent)
                    {
                        Assert.Equal(12.5f, margin.Value);
                        Assert.Equal(12.5f, padding.Value);
                        Assert.Equal(12.5f, position.Value);
                    }
                }
            );
        }

        [Theory]
        [InlineData(Unit.Point)]
        [InlineData(Unit.Percent)]
        [InlineData(Unit.Auto)]
        [InlineData(Unit.Undefined)]
        public void Border_MapsPointAndClearsOtherUnitsToUndefined(Unit unit)
        {
            var length = new Length(12.5f, unit);
            AssertNode(
                w => w.BorderLeft = length,
                n =>
                {
                    var border = n.Style.Border[(int)Edge.Left];
                    if (unit == Unit.Point)
                    {
                        Assert.Equal(Unit.Point, border.Unit);
                        Assert.Equal(12.5f, border.Value);
                    }
                    else
                    {
                        Assert.Equal(Unit.Undefined, border.Unit);
                    }
                }
            );
        }

        [Fact]
        public void MarkNodeAsDirty_WorksForNodeWithoutMeasureFunction()
        {
            var engine = new WidgetEngine();
            var definition = new Probe { Width = 40.Point(), Height = 20.Point() };
            try
            {
                engine.ProcessUI(definition, Bounds);
                var instance = engine.GetRoot();
                var node = engine.GetNode(instance);
                Assert.False(node.HasMeasureFunc);
                Assert.False(node.IsDirty);

                engine.MarkNodeAsDirty(instance);
                Assert.True(node.IsDirty);

                engine.Post(new SignalInfo(instance, () => engine.MarkNodeAsDirty(instance)));
                engine.ProcessUI(definition, Bounds);
                Assert.True(engine.DidLayoutCalculationHappenThisCycle);
            }
            finally
            {
                engine.Shutdown();
            }
        }

        [Fact]
        public void YogaNode_InsertRemoveMoveAndRelayout()
        {
            var root = new YogaNode
            {
                Width = Length.Point(200),
                Height = Length.Point(100),
                FlexDirection = FlexDirections.Row,
            };
            var first = new YogaNode
            {
                Width = Length.Point(50),
                Height = Length.Point(20),
            };
            var second = new YogaNode
            {
                Width = Length.Point(60),
                Height = Length.Point(30),
            };
            root.InsertChild(first, 0);
            root.InsertChild(second, 1);
            root.CalculateLayout(200, 100, Directions.LTR);

            Assert.Equal(2, root.ChildCount);
            Assert.Same(root, first.Owner);
            Assert.Same(root, second.Owner);
            Assert.Equal(0f, first.LayoutX);
            Assert.Equal(50f, first.LayoutWidth);
            Assert.Equal(50f, second.LayoutX);
            Assert.Equal(60f, second.LayoutWidth);

            Assert.True(root.RemoveChild(first));
            Assert.Null(first.Owner);
            Assert.Equal(1, root.ChildCount);
            root.CalculateLayout(200, 100, Directions.LTR);
            Assert.Equal(0f, second.LayoutX);

            root.InsertChild(first, 1);
            root.CalculateLayout(200, 100, Directions.LTR);
            Assert.Equal(0f, second.LayoutX);
            Assert.Equal(60f, first.LayoutX);

            var otherParent = new YogaNode
            {
                Width = Length.Point(80),
                Height = Length.Point(40),
            };
            Assert.Throws<InvalidOperationException>(() => otherParent.InsertChild(first, 0));
            Assert.True(root.RemoveChild(first));
            otherParent.InsertChild(first, 0);
            Assert.Same(otherParent, first.Owner);
            otherParent.CalculateLayout(80, 40, Directions.LTR);
            Assert.Equal(80f, otherParent.LayoutWidth);
            Assert.Equal(50f, first.LayoutWidth);
        }

        [Fact]
        public void YogaNode_RepeatedLayoutTracksPropertyAndAvailableSizeChanges()
        {
            var root = new YogaNode
            {
                Width = Length.Point(100),
                Height = Length.Point(50),
            };
            var child = new YogaNode
            {
                Width = Length.Point(50),
                Height = Length.Point(20),
            };
            root.InsertChild(child, 0);
            root.CalculateLayout(100, 50, Directions.LTR);
            Assert.Equal(50f, child.LayoutWidth);

            root.Width = Length.Point(140);
            Assert.True(root.IsDirty);
            root.CalculateLayout(100, 50, Directions.LTR);
            Assert.Equal(140f, root.LayoutWidth);

            var flexible = new YogaNode
            {
                FlexGrow = 1,
                FlexShrink = 1,
                Width = Length.Auto,
                Height = Length.Point(10),
            };
            var percentRoot = new YogaNode
            {
                Width = Length.Percent(100),
                Height = Length.Percent(100),
                FlexDirection = FlexDirections.Row,
            };
            percentRoot.InsertChild(flexible, 0);
            percentRoot.CalculateLayout(100, 40, Directions.LTR);
            Assert.Equal(100f, flexible.LayoutWidth);

            percentRoot.CalculateLayout(200, 40, Directions.LTR);
            Assert.Equal(200f, flexible.LayoutWidth);

            percentRoot.CalculateLayout(200, 60, Directions.LTR);
            Assert.Equal(60f, percentRoot.LayoutHeight);
        }

        [Fact]
        public void YogaNode_InvokesMeasureAndBaselineCallbacks()
        {
            var measureCalls = new List<(float Width, MeasureMode WidthMode)>();
            var baselineCalls = 0;
            var root = new YogaNode
            {
                Width = Length.Point(200),
                Height = Length.Point(100),
                FlexDirection = FlexDirections.Row,
                AlignItems = Align.Baseline,
            };
            var first = new YogaNode();
            first.MeasureFunction = (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                measureCalls.Add((availableWidth, widthMode));
                return new YogaSize(40, 20);
            };
            first.BaselineFunction = (node, width, height) =>
            {
                baselineCalls++;
                return 12f;
            };
            var second = new YogaNode();
            second.MeasureFunction = (node, availableWidth, widthMode, availableHeight, heightMode) =>
            {
                measureCalls.Add((availableWidth, widthMode));
                return new YogaSize(40, 30);
            };
            second.BaselineFunction = (node, width, height) =>
            {
                baselineCalls++;
                return 6f;
            };
            root.InsertChild(first, 0);
            root.InsertChild(second, 1);

            root.CalculateLayout(200, 100, Directions.LTR);

            Assert.NotEmpty(measureCalls);
            Assert.InRange(baselineCalls, 2, int.MaxValue);
            Assert.True(first.HasMeasureFunc);
            Assert.True(first.HasBaselineFunc);
            Assert.Equal(40f, first.LayoutWidth);
            Assert.Equal(20f, first.LayoutHeight);
            Assert.Equal(40f, second.LayoutWidth);
            Assert.Equal(30f, second.LayoutHeight);
        }

        [Fact]
        public void WidgetTree_MoveInstanceDetachesBeforeReattachingNode()
        {
            var engine = new WidgetEngine();
            var tree = new WidgetTree(engine);
            var parentA = tree.CreateInstance(new Probe(), null);
            var parentB = tree.CreateInstance(new Probe(), parentA);
            var child = tree.CreateInstance(new Probe(), parentA);
            try
            {
                Assert.Equal(2, tree.GetNode(parentA).ChildCount);
                Assert.Equal(0, tree.GetNode(parentB).ChildCount);
                tree.MoveInstance(child, parentB, 0);
                Assert.Equal(1, tree.GetNode(parentA).ChildCount);
                Assert.Equal(1, tree.GetNode(parentB).ChildCount);
                Assert.Same(child, tree.GetNode(parentB).GetChild(0).Context);
                Assert.Same(parentB, tree.GetParentInstance(child));

                tree.MoveInstance(child, parentA, 0);
                Assert.Equal(2, tree.GetNode(parentA).ChildCount);
                Assert.Equal(0, tree.GetNode(parentB).ChildCount);
                Assert.Same(parentA, tree.GetParentInstance(child));
            }
            finally
            {
                tree.RemoveInstance(parentA);
                engine.Shutdown();
            }
        }
    }
}
