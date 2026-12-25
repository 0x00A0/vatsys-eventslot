// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Linq;

namespace VatsysEventSlot.Core
{
    /// <summary>Follows the green rows unless the user has just scrolled.</summary>
    internal sealed class ListPosition
    {
        private const int RowsBelowGreen = 2;

        private static readonly TimeSpan PauseAfterScrolling = TimeSpan.FromSeconds(30);

        private DateTime? _scrolledUtc;

        public bool Follows(DateTime nowUtc) => !_scrolledUtc.HasValue || nowUtc - _scrolledUtc.Value >= PauseAfterScrolling;

        public void ScrolledByHand(DateTime nowUtc)
        {
            _scrolledUtc = nowUtc;
        }

        public void Reset()
        {
            _scrolledUtc = null;
        }

        /// <summary>Keeps two rows visible below green. If green doesn't fit, starts at the first green row.</summary>
        public static int TopRow(IReadOnlyList<SlotRow> rows, int visibleRows)
        {
            var red = rows.Count(r => r.State == SlotState.Late);
            var green = rows.Count(r => r.State == SlotState.Open);
            var shownUntil = Math.Min(rows.Count, red + green + RowsBelowGreen);
            var top = Math.Max(0, shownUntil - visibleRows);
            return green > 0 ? Math.Min(top, red) : top;
        }

        /// <summary>Centres the flight, or returns the current top if it is already visible or not listed.</summary>
        public static int TopRowShowing(IReadOnlyList<SlotRow> rows, string callsign, int currentTop, int visibleRows)
        {
            var row = rows.TakeWhile(r => r.Callsign != callsign).Count();
            if (row == rows.Count || (row >= currentTop && row < currentTop + visibleRows))
            {
                return currentTop;
            }

            return Math.Max(0, row - (visibleRows / 2));
        }
    }
}
