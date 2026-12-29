using System;
using UnityEngine;
using Xunit;

namespace FlexVerse.Test
{
    public class NativeControlsTests
    {
        [Fact]
        public void GenericWidgetAccessorsUseTheConstructedType()
        {
            var number = new Dropdown<int> { Value = 42 };
            var text = new Dropdown<string> { Value = "Steel" };
            number.Value.Activate();
            text.Value.Activate();
            Assert.Equal(42, number.Value.Value);
            Assert.Equal("Steel", text.Value.Value);
        }

        [Theory]
        [InlineData(false, false, 1)]
        [InlineData(true, false, 0)]
        [InlineData(false, true, 0)]
        public void RowsOnlyProposeEnabledChanges(bool initial, bool disabled, int expected)
        {
            int calls = 0;
            Action<bool> changed = value =>
            {
                Assert.True(value);
                calls++;
            };
            var checkbox = new CheckboxRow
            {
                Checked = initial,
                Disabled = disabled,
                OnValueChange = changed,
            };
            checkbox.Checked.Activate();
            checkbox.Disabled.Activate();
            checkbox.OnValueChange.Activate();
            checkbox.ProposeChecked(true);
            Assert.Equal(expected, calls);
            Assert.Equal(initial, checkbox.Checked.Value);

            var radio = new RadioRow
            {
                Checked = initial,
                Disabled = disabled,
                OnValueChange = changed,
            };
            radio.Checked.Activate();
            radio.Disabled.Activate();
            radio.OnValueChange.Activate();
            radio.ProposeChecked(true);
            Assert.Equal(2 * expected, calls);
            Assert.Equal(initial, radio.Checked.Value);
        }

        [Fact]
        public void ExplicitUpperLeftKeepsOrdinaryLabelAlignment()
        {
            var ordinary = new Label();
            var listing = new Label { Content = "Settings", TextAlign = TextAnchor.UpperLeft };
            ordinary.TextAlign.Activate();
            listing.TextAlign.Activate();
            listing.Content.Activate();
            Assert.Equal(TextAnchor.MiddleCenter, ordinary.TextAlign.Value);
            Assert.Equal(TextAnchor.UpperLeft, listing.TextAlign.Value);
            Assert.Equal("Settings", listing.Content.Value);
        }

        [Fact]
        public void RangeIdsAreDistinctAndNeverIdle()
        {
            int first = NativeControl.NewRangeId();
            int second = NativeControl.NewRangeId();
            Assert.NotEqual(0, first);
            Assert.NotEqual(0, second);
            Assert.NotEqual(first, second);
        }

        [Fact]
        public void NumericEditDoesNotReplaceOwnerValue()
        {
            float? change = null;
            var field = new NumericField
            {
                Value = 5f,
                OnValueChange = (Action<float>)(v => change = v),
            };
            field.Value.Activate();
            field.Disabled.Activate();
            field.OnValueChange.Activate();
            field.ProposeValue(5f);
            Assert.Null(change);
            field.ProposeValue(6f);
            Assert.Equal(6f, change);
            Assert.Equal(5f, field.Value.Value);
        }
    }
}
