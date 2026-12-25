// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Linq;
using VatsysEventSlot.Core;
using Xunit;

namespace VatsysEventSlot.Tests
{
    public class CtotTests
    {
        private static DateTime Utc(int day, int hour, int minute) => new DateTime(2026, 12, day, hour, minute, 0, DateTimeKind.Utc);

        private static DateTime?[] Resolve(DateTime now, params string[] texts) =>
            Schedule.Resolve(texts.Select(Ctot.Parse).ToList(), now).ToArray();

        [Theory]
        [InlineData("1326", "1326")]
        [InlineData(" 1326 ", "1326")]
        [InlineData("2026-12-26T12:05:00Z", "1205")]
        [InlineData("2026-12-26T20:05:00+08:00", "1205")]
        [InlineData("2026-12-26 12:05", "1205")]
        public void A_time_is_shown_as_four_digits_in_UTC(string given, string shown)
        {
            Assert.Equal(shown, Ctot.Parse(given).Text);
        }

        [Theory]
        [InlineData("2460")]
        [InlineData("2400")]
        [InlineData("soon")]
        [InlineData("")]
        [InlineData(null)]
        public void Text_that_is_not_a_time_is_kept_and_has_no_time(string given)
        {
            Assert.Equal(given ?? "", Ctot.Parse(given).Text);
            Assert.Null(Resolve(Utc(26, 12, 0), given)[0]);
        }

        [Fact]
        public void A_date_in_the_data_is_kept()
        {
            Assert.Equal(Utc(20, 23, 50), Resolve(Utc(26, 12, 0), "2026-12-20T23:50:00Z")[0]);
        }

        [Fact]
        public void Times_before_and_after_midnight_stay_together()
        {
            var expected = new DateTime?[] { Utc(27, 0, 10), Utc(26, 23, 30), Utc(26, 23, 50) };

            Assert.Equal(expected, Resolve(Utc(26, 22, 0), "0010", "2330", "2350"));
            Assert.Equal(expected, Resolve(Utc(27, 1, 0), "0010", "2330", "2350"));
        }

        [Fact]
        public void Times_within_one_day_fall_on_the_nearest_day()
        {
            Assert.Equal(new DateTime?[] { Utc(26, 12, 0), Utc(26, 16, 0) }, Resolve(Utc(26, 15, 0), "1200", "1600"));
            Assert.Equal(new DateTime?[] { Utc(27, 1, 0) }, Resolve(Utc(26, 23, 0), "0100"));
        }

        [Fact]
        public void Times_spread_over_the_whole_day_start_at_midnight()
        {
            Assert.Equal(new DateTime?[] { Utc(26, 0, 0), Utc(26, 6, 0), Utc(26, 12, 0), Utc(26, 18, 0) },
                Resolve(Utc(26, 9, 0), "0000", "0600", "1200", "1800"));
        }
    }
}
