// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Globalization;

namespace VatsysEventSlot.Core
{
    /// <summary>A CTOT with a date, without one, or unreadable.</summary>
    internal sealed class Ctot
    {
        private const string FourDigits = "HHmm";

        private Ctot(string text, DateTime? utc, TimeSpan? timeOfDay)
        {
            Text = text;
            Utc = utc;
            TimeOfDay = timeOfDay;
        }

        /// <summary>HHmm in UTC, or the original text if unreadable.</summary>
        public string Text { get; }

        /// <summary>Set if the source sent a date.</summary>
        public DateTime? Utc { get; }

        /// <summary>Set if the source sent only a time.</summary>
        public TimeSpan? TimeOfDay { get; }

        public static Ctot Parse(string given)
        {
            var text = (given ?? string.Empty).Trim();
            if (DateTime.TryParseExact(text, FourDigits, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            {
                return new Ctot(text, null, time.TimeOfDay);
            }

            // TryParse also accepts "5" or "12:00" and adds today's date.
            const int dateLength = 10;
            if (text.Length > dateLength
                && DateTime.TryParseExact(text.Substring(0, dateLength), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
                && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var full))
            {
                return new Ctot(full.UtcDateTime.ToString(FourDigits, CultureInfo.InvariantCulture), full.UtcDateTime, null);
            }

            return new Ctot(text, null, null);
        }
    }
}
