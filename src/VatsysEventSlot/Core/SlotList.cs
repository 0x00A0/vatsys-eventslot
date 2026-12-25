// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Linq;

namespace VatsysEventSlot.Core
{
    public enum SlotState
    {
        /// <summary>Too early, or no readable CTOT.</summary>
        Normal,

        Open,

        Late,
    }

    internal sealed class SlotRow
    {
        public SlotRow(string callsign, string ctot, DateTime? ctotUtc, SlotState state)
        {
            Callsign = callsign;
            Ctot = ctot;
            CtotUtc = ctotUtc;
            State = state;
        }

        public string Callsign { get; }

        public string Ctot { get; }

        public DateTime? CtotUtc { get; }

        public SlotState State { get; }
    }

    /// <summary>Matches bookings to pilots by CID. Pilots stay listed after they disconnect.</summary>
    internal sealed class SlotList
    {
        private const int AirportCodeLength = 4;

        private readonly Dictionary<long, SeenPilot> _seen = new Dictionary<long, SeenPilot>();
        private IReadOnlyList<Booking> _bookings = new Booking[0];

        /// <summary>Ignores anything that isn't a four-letter code.</summary>
        public static IReadOnlyList<string> ReadAirports(string typed)
        {
            return typed.ToUpperInvariant()
                .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(code => code.Length == AirportCodeLength)
                .ToList();
        }

        public void SetBookings(IReadOnlyList<Booking> bookings)
        {
            _bookings = bookings;
        }

        public void SetOnline(IEnumerable<OnlinePilot> pilots)
        {
            foreach (var pilot in pilots)
            {
                if (!_seen.TryGetValue(pilot.Cid, out var seen))
                {
                    _seen[pilot.Cid] = seen = new SeenPilot();
                }

                seen.Callsign = pilot.Callsign;
                seen.Departures.Add(pilot.Departure);
            }
        }

        /// <summary>Unreadable CTOTs go last. Empty departures means all.</summary>
        public IReadOnlyList<SlotRow> Rows(DateTime nowUtc, IReadOnlyCollection<string> departures, GreenPeriod green)
        {
            // Use all bookings here, or the filter could change the dates.
            var times = Schedule.Resolve(_bookings.Select(b => b.Ctot).ToList(), nowUtc);
            var rows = new List<SlotRow>();
            for (var i = 0; i < _bookings.Count; i++)
            {
                if (_seen.TryGetValue(_bookings[i].Cid, out var pilot)
                    && (departures.Count == 0 || pilot.Departures.Overlaps(departures)))
                {
                    var state = times[i].HasValue ? green.StateAt(nowUtc, times[i].Value) : SlotState.Normal;
                    rows.Add(new SlotRow(pilot.Callsign, _bookings[i].Ctot.Text, times[i], state));
                }
            }

            return rows.OrderBy(r => r.CtotUtc ?? DateTime.MaxValue).ThenBy(r => r.Callsign, StringComparer.Ordinal).ToList();
        }

        private sealed class SeenPilot
        {
            public string Callsign { get; set; }

            /// <summary>All departures filed so far, so a new flight plan doesn't hide the flight.</summary>
            public HashSet<string> Departures { get; } = new HashSet<string>();
        }
    }
}
