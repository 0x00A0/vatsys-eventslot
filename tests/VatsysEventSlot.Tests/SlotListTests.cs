// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Linq;
using VatsysEventSlot.Core;
using Xunit;

namespace VatsysEventSlot.Tests
{
    public class SlotListTests
    {
        private static readonly string[] Everywhere = new string[0];

        private static DateTime At(int hour, int minute) => new DateTime(2026, 12, 26, hour, minute, 0, DateTimeKind.Utc);

        private static Booking Booked(long cid, string ctot) => new Booking(cid, Ctot.Parse(ctot));

        private static OnlinePilot Pilot(long cid, string callsign, string departure = "ZPJH") =>
            new OnlinePilot(cid, callsign, departure);

        private static SlotList List(params Booking[] bookings)
        {
            var list = new SlotList();
            list.SetBookings(bookings);
            return list;
        }

        private static string[] Shown(SlotList list, DateTime now, params string[] departures) =>
            list.Rows(now, departures, GreenPeriod.Default).Select(r => r.Callsign + " " + r.Ctot).ToArray();

        private static SlotState StateAt(SlotList list, DateTime now) => Assert.Single(list.Rows(now, Everywhere, GreenPeriod.Default)).State;

        [Fact]
        public void Only_booked_pilots_who_have_been_online_are_listed_in_time_order()
        {
            var list = List(Booked(1, "1300"), Booked(2, "1200"), Booked(3, "1230"));
            list.SetOnline(new[] { Pilot(1, "TST1"), Pilot(2, "TST2"), Pilot(9, "TST9") });

            Assert.Equal(new[] { "TST2 1200", "TST1 1300" }, Shown(list, At(12, 0)));
        }

        [Fact]
        public void Rows_cross_midnight_in_order_and_unreadable_times_come_last()
        {
            var list = List(Booked(1, "soon"), Booked(2, "0010"), Booked(3, "2350"));
            list.SetOnline(new[] { Pilot(1, "TST1"), Pilot(2, "TST2"), Pilot(3, "TST3") });

            Assert.Equal(new[] { "TST3 2350", "TST2 0010", "TST1 soon" }, Shown(list, At(23, 0)));
        }

        [Fact]
        public void A_pilot_who_disconnects_stays_with_the_last_callsign()
        {
            var list = List(Booked(1, "1200"));
            list.SetOnline(new[] { Pilot(1, "TST1") });
            list.SetOnline(new OnlinePilot[0]);

            Assert.Equal(new[] { "TST1 1200" }, Shown(list, At(11, 1)));
        }

        [Fact]
        public void A_new_callsign_replaces_the_old_one()
        {
            var list = List(Booked(1, "1200"));
            list.SetOnline(new[] { Pilot(1, "TST1") });
            list.SetOnline(new[] { Pilot(1, "TST2") });

            Assert.Equal(new[] { "TST2 1200" }, Shown(list, At(11, 1)));
        }

        [Fact]
        public void Refreshed_bookings_keep_who_has_been_seen()
        {
            var list = List(Booked(1, "1200"));
            list.SetOnline(new[] { Pilot(1, "TST1") });
            list.SetBookings(new[] { Booked(1, "1215") });

            Assert.Equal(new[] { "TST1 1215" }, Shown(list, At(11, 5)));
        }

        [Fact]
        public void A_pilot_who_was_online_before_booking_is_listed_after_the_refresh()
        {
            var list = List(Booked(1, "1200"));
            list.SetOnline(new[] { Pilot(1, "TST1"), Pilot(2, "TST2") });
            list.SetBookings(new[] { Booked(1, "1200"), Booked(2, "1210") });

            Assert.Equal(new[] { "TST1 1200", "TST2 1210" }, Shown(list, At(11, 0)));
        }

        [Fact]
        public void The_state_follows_the_green_period()
        {
            var list = List(Booked(1, "1200"));
            list.SetOnline(new[] { Pilot(1, "TST1") });

            Assert.Equal(SlotState.Normal, StateAt(list, At(11, 54)));
            Assert.Equal(SlotState.Open, StateAt(list, At(12, 0)));
            Assert.Equal(SlotState.Late, StateAt(list, At(12, 11)));
        }

        [Fact]
        public void A_booking_without_a_readable_time_is_always_normal()
        {
            var list = List(Booked(1, "soon"));
            list.SetOnline(new[] { Pilot(1, "TST1") });

            Assert.Equal(SlotState.Normal, StateAt(list, At(12, 0)));
        }

        [Fact]
        public void Departure_airports_narrow_the_list()
        {
            var list = List(Booked(1, "1200"), Booked(2, "1210"), Booked(3, "1220"));
            list.SetOnline(new[] { Pilot(1, "TST1"), Pilot(2, "TST2", "ZGGG"), Pilot(3, "TST3", "") });

            Assert.Equal(new[] { "TST1 1200" }, Shown(list, At(11, 0), "ZPJH"));
            Assert.Equal(new[] { "TST1 1200", "TST2 1210" }, Shown(list, At(11, 0), "ZPJH", "ZGGG"));
        }

        [Fact]
        public void A_new_flight_plan_after_landing_does_not_remove_the_flight()
        {
            var list = List(Booked(1, "1200"));
            list.SetOnline(new[] { Pilot(1, "TST1", "ZPJH") });
            list.SetOnline(new[] { Pilot(1, "TST1", "ZPLJ") });

            Assert.Equal(new[] { "TST1 1200" }, Shown(list, At(15, 0), "ZPJH"));
        }

        [Theory]
        [InlineData("", new string[0])]
        [InlineData("zpjh, zggg ZBAA", new[] { "ZPJH", "ZGGG", "ZBAA" })]
        [InlineData("ZPJH ZG", new[] { "ZPJH" })]
        public void Departure_airports_are_read_from_typed_text(string typed, string[] expected)
        {
            Assert.Equal(expected, SlotList.ReadAirports(typed));
        }
    }
}
