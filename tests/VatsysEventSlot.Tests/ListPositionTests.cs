// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Linq;
using VatsysEventSlot.Core;
using Xunit;

namespace VatsysEventSlot.Tests
{
    public class ListPositionTests
    {
        private static DateTime At(int hour, int minute, int second = 0) => new DateTime(2026, 12, 26, hour, minute, second, DateTimeKind.Utc);

        private static SlotRow[] Rows(int red, int green, int normal) =>
            Enumerable.Repeat(SlotState.Late, red)
                .Concat(Enumerable.Repeat(SlotState.Open, green))
                .Concat(Enumerable.Repeat(SlotState.Normal, normal))
                .Select(state => new SlotRow("TST1", "", null, state))
                .ToArray();

        [Theory]
        [InlineData(20, 4, 20, 16)] // rows 16-25: 4 red, 4 green, 2 below
        [InlineData(20, 0, 20, 12)] // no green
        [InlineData(20, 8, 20, 20)]
        [InlineData(20, 9, 20, 20)] // green doesn't fit
        [InlineData(20, 30, 20, 20)]
        [InlineData(20, 4, 1, 15)] // only one row below
        [InlineData(20, 0, 0, 10)]
        [InlineData(2, 4, 20, 0)]
        [InlineData(0, 0, 20, 0)]
        [InlineData(0, 0, 0, 0)]
        public void Ten_visible_rows_end_two_below_the_green_ones(int red, int green, int normal, int expectedTop)
        {
            Assert.Equal(expectedTop, ListPosition.TopRow(Rows(red, green, normal), 10));
        }

        [Theory]
        [InlineData("TST20", 0, 15)] // below the window
        [InlineData("TST20", 25, 15)] // above it
        [InlineData("TST20", 20, 20)] // first visible row
        [InlineData("TST20", 11, 11)] // last visible row
        [InlineData("TST20", 10, 15)]
        [InlineData("TST2", 20, 0)]
        [InlineData("TST99", 7, 7)] // not listed
        [InlineData(null, 7, 7)]
        public void The_selected_flight_is_brought_into_view(string callsign, int currentTop, int expectedTop)
        {
            var rows = Enumerable.Range(0, 40).Select(i => new SlotRow("TST" + i, "", null, SlotState.Normal)).ToArray();

            Assert.Equal(expectedTop, ListPosition.TopRowShowing(rows, callsign, currentTop, 10));
        }

        [Fact]
        public void Scrolling_by_hand_pauses_following_for_thirty_seconds()
        {
            var position = new ListPosition();
            Assert.True(position.Follows(At(12, 0)));

            position.ScrolledByHand(At(12, 0));
            Assert.False(position.Follows(At(12, 0, 29)));

            position.ScrolledByHand(At(12, 0, 20));
            Assert.False(position.Follows(At(12, 0, 49)));
            Assert.True(position.Follows(At(12, 0, 50)));
        }

        [Fact]
        public void Opening_the_window_again_follows_at_once()
        {
            var position = new ListPosition();
            position.ScrolledByHand(At(12, 0));
            position.Reset();

            Assert.True(position.Follows(At(12, 0, 1)));
        }
    }
}
