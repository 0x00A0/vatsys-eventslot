// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using VatsysEventSlot.Core;
using Xunit;

namespace VatsysEventSlot.Tests
{
    public class GreenPeriodTests
    {
        private static readonly DateTime Ctot = new DateTime(2026, 12, 26, 12, 0, 0, DateTimeKind.Utc);

        [Theory]
        [InlineData("-5", "+10", -6, SlotState.Normal)]
        [InlineData("-5", "+10", -5, SlotState.Open)]
        [InlineData("-5", "+10", 10, SlotState.Open)]
        [InlineData("-5", "+10", 11, SlotState.Late)]
        [InlineData("-20", "-5", -21, SlotState.Normal)]
        [InlineData("-20", "-5", -20, SlotState.Open)]
        [InlineData("-20", " -5 ", -5, SlotState.Open)]
        [InlineData("-20", "-5", -4, SlotState.Late)]
        public void A_flight_is_green_within_the_typed_minutes_and_red_afterwards(string from, string to, int minutesFromCtot, SlotState expected)
        {
            Assert.Equal(expected, GreenPeriod.ReadOrNull(from, to).StateAt(Ctot.AddMinutes(minutesFromCtot), Ctot));
        }

        [Theory]
        [InlineData("", "10")]
        [InlineData("-", "10")]
        [InlineData("-5", "ten")]
        [InlineData("-5", "1.5")]
        [InlineData("10", "-5")]
        [InlineData("5", "5")]
        [InlineData("-1441", "10")]
        [InlineData("-5", "99999999999")]
        public void Text_that_is_not_a_period_is_refused(string from, string to)
        {
            Assert.Null(GreenPeriod.ReadOrNull(from, to));
        }
    }
}
