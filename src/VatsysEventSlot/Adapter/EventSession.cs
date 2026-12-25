// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VatsysEventSlot.Core;

namespace VatsysEventSlot
{
    /// <summary>The loaded event. GUI thread only.</summary>
    internal sealed class EventSession
    {
        private const string OnlineDataLink = "https://data.vatsim.net/v3/vatsim-data.json";

        private static readonly TimeSpan OnlineInterval = TimeSpan.FromSeconds(60);
        private static readonly TimeSpan BookingsInterval = TimeSpan.FromMinutes(5);

        private DataSource _source;
        private string _eventCode;
        private SlotList _list;
        private bool _refreshing;
        private DateTime _onlineDueUtc;
        private DateTime _bookingsDueUtc;
        private string _onlineProblem;
        private string _bookingsProblem;

        /// <summary>Empty means all airports.</summary>
        public IReadOnlyList<string> Departures { get; set; } = new string[0];

        public GreenPeriod Green { get; set; } = GreenPeriod.Default;

        /// <summary>Last refresh without errors.</summary>
        public DateTime? LastUpdatedUtc { get; private set; }

        /// <summary>Last refresh error, or null.</summary>
        public string Problem => _bookingsProblem ?? _onlineProblem;

        public IReadOnlyList<SlotRow> Rows(DateTime nowUtc)
        {
            return _list?.Rows(nowUtc, Departures, Green) ?? new SlotRow[0];
        }

        /// <summary>Returns the number of bookings. Don't call it again while it is still running.</summary>
        public async Task<int> LoadAsync(DataSource source, string eventCode)
        {
            _list = null;
            _onlineProblem = null;
            _bookingsProblem = null;
            LastUpdatedUtc = null;

            var bookings = await ReadBookingsAsync(source, eventCode);
            _source = source;
            _eventCode = eventCode;
            _list = new SlotList();
            _list.SetBookings(bookings);
            _bookingsDueUtc = DateTime.UtcNow + BookingsInterval;
            _onlineDueUtc = DateTime.MinValue;
            await RefreshIfDueAsync();
            return bookings.Count;
        }

        /// <summary>Forces a full refresh next time.</summary>
        public void MakeDue()
        {
            _onlineDueUtc = DateTime.MinValue;
            _bookingsDueUtc = DateTime.MinValue;
        }

        /// <summary>Keeps the old data if a refresh fails.</summary>
        public async Task RefreshIfDueAsync()
        {
            if (_list == null || _refreshing)
            {
                return;
            }

            _refreshing = true;
            try
            {
                var list = _list;
                if (DateTime.UtcNow >= _bookingsDueUtc)
                {
                    await RefreshBookingsAsync(list);
                }

                if (ReferenceEquals(list, _list) && DateTime.UtcNow >= _onlineDueUtc)
                {
                    await RefreshOnlineAsync(list);
                }
            }
            finally
            {
                _refreshing = false;
            }
        }

        private static Task<IReadOnlyList<Booking>> ReadBookingsAsync(DataSource source, string eventCode)
        {
            return WebReader.ReadAsync(source.LinkFor(eventCode), text => Reply.ReadBookings(text, source));
        }

        private async Task RefreshBookingsAsync(SlotList list)
        {
            string problem = null;
            try
            {
                var bookings = await ReadBookingsAsync(_source, _eventCode);
                list.SetBookings(bookings);
            }
            catch (Exception ex)
            {
                problem = "Bookings: " + ex.Message;
            }

            // Another event may have been loaded in the meantime.
            if (ReferenceEquals(list, _list))
            {
                _bookingsProblem = problem;
                _bookingsDueUtc = DateTime.UtcNow + (problem == null ? BookingsInterval : OnlineInterval);
            }
        }

        private async Task RefreshOnlineAsync(SlotList list)
        {
            string problem = null;
            try
            {
                var pilots = await WebReader.ReadAsync(OnlineDataLink, Reply.ReadOnlinePilots);
                list.SetOnline(pilots);
            }
            catch (Exception ex)
            {
                problem = "Online data: " + ex.Message;
            }

            if (ReferenceEquals(list, _list))
            {
                _onlineProblem = problem;
                _onlineDueUtc = DateTime.UtcNow + OnlineInterval;
                if (Problem == null)
                {
                    LastUpdatedUtc = DateTime.UtcNow;
                }
            }
        }
    }
}
