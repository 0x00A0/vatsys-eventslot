// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Globalization;

namespace VatsysEventSlot.Core
{
    /// <summary>Minutes from CTOT, negative is before.</summary>
    internal sealed class GreenPeriod
    {
        private const int LongestMinutes = 24 * 60;

        public static readonly GreenPeriod Default = new GreenPeriod(-5, 10);

        private GreenPeriod(int fromMinutes, int toMinutes)
        {
            FromMinutes = fromMinutes;
            ToMinutes = toMinutes;
        }

        public int FromMinutes { get; }

        public int ToMinutes { get; }

        /// <summary>Null if invalid.</summary>
        public static GreenPeriod ReadOrNull(string from, string to)
        {
            return TryReadMinutes(from, out var fromMinutes) && TryReadMinutes(to, out var toMinutes) && fromMinutes < toMinutes
                ? new GreenPeriod(fromMinutes, toMinutes)
                : null;
        }

        public SlotState StateAt(DateTime nowUtc, DateTime ctotUtc)
        {
            if (nowUtc < ctotUtc.AddMinutes(FromMinutes))
            {
                return SlotState.Normal;
            }

            return nowUtc <= ctotUtc.AddMinutes(ToMinutes) ? SlotState.Open : SlotState.Late;
        }

        private static bool TryReadMinutes(string text, out int minutes)
        {
            const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
            return int.TryParse(text, style, CultureInfo.InvariantCulture, out minutes)
                && minutes >= -LongestMinutes
                && minutes <= LongestMinutes;
        }
    }
}
