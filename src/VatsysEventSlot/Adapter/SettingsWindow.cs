// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using vatsys;
using VATSYSControls;
using VatsysEventSlot.Core;

namespace VatsysEventSlot
{
    internal sealed class SettingsWindow : BaseForm
    {
        private const int ClientWidth = 470;
        private const int CaptionWidth = 180;
        private const int LoadWidth = 90;
        private const int RowStep = WindowLayout.RowHeight + 8;
        private const int RowCount = 7;
        private const int MinutesWidth = 60;
        private const int WordWidth = 40;
        private const int TickMilliseconds = 1000;

        private readonly EventSession _session;
        private readonly PluginSettings _settings = new PluginSettings();
        private readonly IReadOnlyList<DataSource> _sources = new DataSource[0];
        private readonly DropDownBox _source;
        private readonly TextField _eventCode;
        private readonly TextField _departures;
        private readonly TextField _greenFrom;
        private readonly TextField _greenTo;
        private readonly GenericButton _load;
        private readonly TextLabel _status;
        private readonly TextLabel _updated;
        private readonly Timer _timer = new Timer { Interval = TickMilliseconds };

        public SettingsWindow(EventSession session)
        {
            _session = session;
            const int m = WindowLayout.Margin;
            const int fieldX = m + CaptionWidth;
            const int fieldWidth = ClientWidth - fieldX - m;
            const int lineWidth = ClientWidth - (2 * m);

            WindowLayout.SetUp(this, "Event Slot Settings", "VatsysEventSlotSettings", ClientWidth, (2 * m) + (RowCount * RowStep));
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Resizeable = false;

            WindowLayout.AddLine(this, m, RowY(0), CaptionWidth, "Data source");
            _source = WindowLayout.Add(this, new DropDownBox(), fieldX, RowY(0), fieldWidth);
            _source.BackColor = BackColor;
            _source.ForeColor = Colours.GetColour(Colours.Identities.InteractiveText);
            WindowLayout.AddLine(this, m, RowY(1), CaptionWidth, "Event code");
            _eventCode = WindowLayout.Add(this, new TextField(), fieldX, RowY(1), fieldWidth);
            WindowLayout.AddLine(this, m, RowY(2), CaptionWidth, "Departures (optional)");
            _departures = WindowLayout.Add(this, new TextField { CharacterCasing = CharacterCasing.Upper }, fieldX, RowY(2), fieldWidth);
            const int greenToX = fieldX + MinutesWidth + WordWidth;
            WindowLayout.AddLine(this, m, RowY(3), CaptionWidth, "CTOT window");
            _greenFrom = WindowLayout.Add(this, new TextField(), fieldX, RowY(3), MinutesWidth);
            WindowLayout.AddLine(this, fieldX + MinutesWidth, RowY(3), WordWidth, "to").TextAlign = ContentAlignment.MiddleCenter;
            _greenTo = WindowLayout.Add(this, new TextField(), greenToX, RowY(3), MinutesWidth);
            WindowLayout.AddLine(this, greenToX + MinutesWidth, RowY(3), WordWidth, "min").TextAlign = ContentAlignment.MiddleCenter;
            _load = WindowLayout.Add(this, new GenericButton(), fieldX, RowY(4), LoadWidth, "Load");
            _status = WindowLayout.AddLine(this, m, RowY(5), lineWidth);
            _updated = WindowLayout.AddLine(this, m, RowY(6), lineWidth);

            _source.SelectedIndexChanged += (s, e) => Guard(OnSourceChosen);
            _eventCode.OnReturn += (s, e) => Load();
            _departures.TextChanged += (s, e) => Guard(() => _session.Departures = SlotList.ReadAirports(_departures.Text));
            _load.Click += (s, e) => Load();
            _timer.Tick += (s, e) => Guard(ShowUpdated);

            try
            {
                _settings = PluginFiles.ReadSettings();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }

            _session.Green = _settings.Green;
            _greenFrom.Text = Signed(_settings.Green.FromMinutes);
            _greenTo.Text = Signed(_settings.Green.ToMinutes);
            _greenFrom.TextChanged += (s, e) => Guard(OnGreenTyped);
            _greenTo.TextChanged += (s, e) => Guard(OnGreenTyped);

            try
            {
                _sources = PluginFiles.ReadDataSources();
                _source.Items = _sources.Select(s => s.Name).ToList();
                _source.SelectedIndex = Math.Max(0, _source.ItemIndex(_settings.DataSource));
            }
            catch (Exception ex)
            {
                _load.Enabled = false;
                _status.Text = "Data sources: " + ex.Message;
            }
        }

        private DataSource Chosen => _sources[_source.SelectedIndex];

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            _timer.Enabled = Visible;
            Guard(ShowUpdated);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
            }

            base.Dispose(disposing);
        }

        private static int RowY(int row) => WindowLayout.Margin + (row * RowStep);

        private static string Signed(int minutes) => minutes.ToString("+0;-0;0", CultureInfo.InvariantCulture);

        /// <summary>Applied while typing. Invalid input is marked and ignored.</summary>
        private void OnGreenTyped()
        {
            var green = GreenPeriod.ReadOrNull(_greenFrom.Text, _greenTo.Text);
            _greenFrom.ErrorMode(green == null);
            _greenTo.ErrorMode(green == null);
            if (green != null)
            {
                _session.Green = _settings.Green = green;
                PluginFiles.Save(_settings);
            }
        }

        private void OnSourceChosen()
        {
            _eventCode.Enabled = Chosen.NeedsEventCode;
        }

        private new async void Load()
        {
            try
            {
                if (!_load.Enabled)
                {
                    return;
                }

                var source = Chosen;
                var eventCode = _eventCode.Text.Trim();
                if (source.NeedsEventCode && eventCode.Length == 0)
                {
                    _status.Text = "Enter an event code.";
                    return;
                }

                _load.Enabled = false;
                _status.Text = "Loading...";
                try
                {
                    var count = await _session.LoadAsync(source, eventCode);
                    _status.Text = count + " bookings loaded.";
                }
                finally
                {
                    _load.Enabled = true;
                }

                _settings.DataSource = source.Name;
                PluginFiles.Save(_settings);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowUpdated()
        {
            var updated = _session.LastUpdatedUtc;
            _updated.Text = updated.HasValue
                ? "Last updated " + updated.Value.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " UTC"
                : string.Empty;
        }

        /// <summary>An unhandled exception would crash vatSys.</summary>
        private void Guard(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            if (!IsDisposed)
            {
                _status.Text = ex.Message;
            }
        }
    }
}
