// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Linq;
using VatsysEventSlot.Core;
using Xunit;

namespace VatsysEventSlot.Tests
{
    public class ReplyTests
    {
        private static readonly DataSource Flat = new DataSource("Flat", "https://a.example/{event_code}", "cid", "slot");
        private static readonly DataSource Nested = new DataSource("Nested", "https://b.example", "booking.user.cid", "enter_at");

        [Fact]
        public void Bookings_are_read_from_flat_fields()
        {
            var bookings = Reply.ReadBookings(@"[{""cid"":9000001,""slot"":""1326""},{""cid"":9000002,""slot"":""0010""}]", Flat);

            Assert.Equal(new long[] { 9000001, 9000002 }, bookings.Select(b => b.Cid));
            Assert.Equal(new[] { "1326", "0010" }, bookings.Select(b => b.Ctot.Text));
        }

        [Fact]
        public void Bookings_are_read_from_nested_fields_and_a_CID_in_text()
        {
            var booking = Assert.Single(Reply.ReadBookings(
                @"[{""enter_at"":""2026-09-19T12:05:00Z"",""booking"":{""user"":{""cid"":""9000001""}}}]", Nested));

            Assert.Equal(9000001, booking.Cid);
            Assert.Equal("1205", booking.Ctot.Text);
        }

        [Fact]
        public void Entries_without_a_CID_are_left_out()
        {
            Assert.Empty(Reply.ReadBookings(
                @"[{""enter_at"":""2026-09-19T12:05:00Z"",""booking"":null},{""booking"":{""user"":null}},{},7,null,{""booking"":{""user"":{""cid"":""abc""}}}]", Nested));
        }

        [Fact]
        public void A_pilot_with_two_bookings_keeps_both()
        {
            Assert.Equal(2, Reply.ReadBookings(@"[{""cid"":9000001,""slot"":""1326""},{""cid"":9000001,""slot"":""1500""}]", Flat).Count);
        }

        [Fact]
        public void A_reply_that_is_not_a_list_is_refused()
        {
            Assert.Throws<FormatException>(() => Reply.ReadBookings("{}", Flat));
            Assert.Throws<FormatException>(() => Reply.ReadBookings("<html>", Flat));
        }

        [Fact]
        public void The_reason_the_data_source_gives_is_shown()
        {
            var error = Assert.Throws<FormatException>(() => Reply.ReadBookings(@"{""error"":""No such event.""}", Flat));

            Assert.Equal("No such event.", error.Message);
            Assert.Equal("No such event.", Reply.DescribeFailure(404, @"{""error"":""No such event.""}"));
        }

        [Fact]
        public void Without_a_reason_the_status_code_is_shown()
        {
            Assert.Equal("The server answered with HTTP 502.", Reply.DescribeFailure(502, "<html>"));
            Assert.Equal("The server answered with HTTP 500.", Reply.DescribeFailure(500, @"{""error"":{""a"":1}}"));
        }

        [Fact]
        public void Online_pilots_are_read_with_and_without_a_flight_plan()
        {
            var pilots = Reply.ReadOnlinePilots(@"{""pilots"":[
                {""cid"":9000001,""callsign"":""TST101"",""flight_plan"":{""departure"":""zpjh""}},
                {""cid"":9000002,""callsign"":""TST102"",""flight_plan"":null}]}");

            Assert.Equal(("TST101", "ZPJH"), (pilots[0].Callsign, pilots[0].Departure));
            Assert.Equal((9000002L, ""), (pilots[1].Cid, pilots[1].Departure));
        }

        [Fact]
        public void Online_data_without_pilots_is_refused()
        {
            Assert.Throws<FormatException>(() => Reply.ReadOnlinePilots("{}"));
        }
    }
}
