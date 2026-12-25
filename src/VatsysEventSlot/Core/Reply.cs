// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace VatsysEventSlot.Core
{
    internal sealed class Booking
    {
        public Booking(long cid, Ctot ctot)
        {
            Cid = cid;
            Ctot = ctot;
        }

        public long Cid { get; }

        public Ctot Ctot { get; }
    }

    /// <summary>Departure is empty without a flight plan.</summary>
    internal sealed class OnlinePilot
    {
        public OnlinePilot(long cid, string callsign, string departure)
        {
            Cid = cid;
            Callsign = callsign;
            Departure = departure;
        }

        public long Cid { get; }

        public string Callsign { get; }

        public string Departure { get; }
    }

    internal static class Reply
    {
        /// <summary>Skips entries without a CID. Throws FormatException if it isn't a list.</summary>
        public static IReadOnlyList<Booking> ReadBookings(string text, DataSource source)
        {
            var reply = Json.Parse(text);
            if (!(reply is JArray entries))
            {
                var reason = Json.TextAt(reply, "error");
                throw new FormatException(reason.Length > 0 ? reason : "The reply is not a list of bookings.");
            }

            var bookings = new List<Booking>();
            foreach (var entry in entries)
            {
                if (TryReadCid(entry, source.CidPath, out var cid))
                {
                    bookings.Add(new Booking(cid, Ctot.Parse(Json.TextAt(entry, source.CtotPath))));
                }
            }

            return bookings;
        }

        public static IReadOnlyList<OnlinePilot> ReadOnlinePilots(string text)
        {
            if (!(Json.Parse(text) is JObject root) || !(root["pilots"] is JArray entries))
            {
                throw new FormatException("The VATSIM data has no list of pilots.");
            }

            var pilots = new List<OnlinePilot>();
            foreach (var entry in entries.OfType<JObject>())
            {
                if (TryReadCid(entry, "cid", out var cid))
                {
                    pilots.Add(new OnlinePilot(
                        cid,
                        Json.TextAt(entry, "callsign"),
                        Json.TextAt(entry, "flight_plan.departure").Trim().ToUpperInvariant()));
                }
            }

            return pilots;
        }

        /// <summary>Uses the server's own error if there is one.</summary>
        public static string DescribeFailure(int statusCode, string body)
        {
            try
            {
                var reason = Json.TextAt(Json.Parse(body), "error");
                if (reason.Length > 0)
                {
                    return reason;
                }
            }
            catch (FormatException)
            {
                // Probably an HTML error page.
            }

            return "The server answered with HTTP " + statusCode.ToString(CultureInfo.InvariantCulture) + ".";
        }

        private static bool TryReadCid(JToken entry, string path, out long cid)
        {
            return long.TryParse(Json.TextAt(entry, path), NumberStyles.None, CultureInfo.InvariantCulture, out cid);
        }
    }
}
