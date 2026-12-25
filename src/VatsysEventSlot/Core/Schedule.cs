// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Linq;

namespace VatsysEventSlot.Core
{
    /// <summary>Adds dates to CTOTs that have none.</summary>
    internal static class Schedule
    {
        private static readonly TimeSpan Day = TimeSpan.FromDays(1);

        /// <summary>
        /// Null for unreadable times. The longest gap between times is where the event ends and
        /// starts. The event then goes on the day closest to now.
        /// </summary>
        public static IReadOnlyList<DateTime?> Resolve(IReadOnlyList<Ctot> ctots, DateTime nowUtc)
        {
            var times = ctots.Where(c => c.TimeOfDay.HasValue).Select(c => c.TimeOfDay.Value).Distinct().OrderBy(t => t).ToList();
            if (times.Count == 0)
            {
                return ctots.Select(c => c.Utc).ToList();
            }

            var first = FirstTime(times);
            var length = times.Max(t => After(first, t));
            var middle = nowUtc.Date + first + TimeSpan.FromTicks(length.Ticks / 2);
            var daysAway = Math.Round((nowUtc - middle).TotalDays, MidpointRounding.AwayFromZero);
            var start = nowUtc.Date.AddDays(daysAway) + first;

            return ctots.Select(c => c.TimeOfDay.HasValue ? start + After(first, c.TimeOfDay.Value) : c.Utc).ToList();
        }

        private static TimeSpan FirstTime(IReadOnlyList<TimeSpan> sorted)
        {
            // Try midnight first so it wins ties.
            var first = sorted[0];
            var longest = first + Day - sorted[sorted.Count - 1];
            for (var i = 1; i < sorted.Count; i++)
            {
                var gap = sorted[i] - sorted[i - 1];
                if (gap > longest)
                {
                    longest = gap;
                    first = sorted[i];
                }
            }

            return first;
        }

        private static TimeSpan After(TimeSpan first, TimeSpan time)
        {
            return time >= first ? time - first : time + Day - first;
        }
    }
}
