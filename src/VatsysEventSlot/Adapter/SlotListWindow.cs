// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using vatsys;
using VatsysEventSlot.Core;

namespace VatsysEventSlot
{
    /// <summary>Refreshes only while open.</summary>
    internal sealed class SlotListWindow : BaseForm
    {
        private const int ClientWidth = 200;
        private const int ClientHeight = 400;
        private const int TickMilliseconds = 1000;
        private const int CallsignColumn = 0;
        private const int ProblemLines = 3;
        private const int ScrollBarWidth = 20;
        private const int WheelRows = 3;
        private const int SelectionBorder = 2;

        private readonly EventSession _session;
        private readonly ListPosition _position = new ListPosition();
        private readonly DataGridView _grid;
        private readonly VATSYSControls.ScrollBar _scrollBar;
        private readonly Label _problem;
        private readonly Timer _timer = new Timer { Interval = TickMilliseconds };
        private IReadOnlyList<SlotRow> _rows = new SlotRow[0];
        private bool _movingList;
        private string _selectedCallsign;
        private bool _showSelected;

        public SlotListWindow(EventSession session)
        {
            _session = session;
            WindowLayout.SetUp(this, "Event Slot", "VatsysEventSlotList", ClientWidth, ClientHeight);
            MinimumSize = new Size(ClientWidth, ClientHeight / 2);

            _grid = CreateGrid();
            // vatSys's TextLabel ignores ForeColor.
            _problem = new Label
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                AutoEllipsis = true,
                Height = ProblemLines * WindowLayout.RowHeight,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Colours.GetColour(Colours.Identities.WindowEmergency),
                Visible = false,
            };
            _scrollBar = new VATSYSControls.ScrollBar
            {
                Dock = DockStyle.Right,
                Width = ScrollBarWidth,
                BackColor = Colours.GetColour(Colours.Identities.WindowButtonSelected),
                ForeColor = Colours.GetColour(Colours.Identities.WindowBackground),
            };
            Controls.Add(_grid);
            Controls.Add(_scrollBar);
            Controls.Add(_problem);

            _grid.CellValueNeeded += OnCellValueNeeded;
            _grid.CellFormatting += OnCellFormatting;
            _grid.RowPostPaint += OnRowPostPaint;
            _grid.Scroll += (s, e) => OnScrolledByHand(ShowPosition);
            _grid.MouseWheel += OnMouseWheel;
            _scrollBar.MouseWheel += OnMouseWheel;
            _scrollBar.Scroll += (s, e) => OnScrolledByHand(MoveToScrollBar);
            _scrollBar.Scrolling += (s, e) => OnScrolledByHand(MoveToScrollBar);
            _timer.Tick += OnTick;
            MMI.SelectedTrackChanged += OnTrackSelected;
            MMI.SelectedGroundTrackChanged += OnGroundTrackSelected;
            OnTrackSelected(this, EventArgs.Empty);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            _timer.Enabled = Visible;
            if (Visible)
            {
                _session.MakeDue();
                _position.Reset();
                _showSelected = true;
                OnTick(this, EventArgs.Empty);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
                MMI.SelectedTrackChanged -= OnTrackSelected;
                MMI.SelectedGroundTrackChanged -= OnGroundTrackSelected;
            }

            base.Dispose(disposing);
        }

        private DataGridView CreateGrid()
        {
            var background = Colours.GetColour(Colours.Identities.WindowBackground);
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                Font = Font,
                VirtualMode = true,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = WindowLayout.RowHeight,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                BorderStyle = BorderStyle.None,
                BackgroundColor = background,
                ScrollBars = ScrollBars.None, // see _scrollBar
            };
            grid.RowTemplate.Height = WindowLayout.RowHeight;

            var header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = header.SelectionBackColor = background;
            header.ForeColor = header.SelectionForeColor = Colours.GetColour(Colours.Identities.NonInteractiveText);

            foreach (var title in new[] { "CALLSIGN", "CTOT" })
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, SortMode = DataGridViewColumnSortMode.NotSortable });
            }

            return grid;
        }

        private async void OnTick(object sender, EventArgs e)
        {
            try
            {
                ShowRows();
                await _session.RefreshIfDueAsync();
            }
            catch (Exception ex)
            {
                ShowProblem(ex.Message);
            }
        }

        private void ShowRows()
        {
            var now = DateTime.UtcNow;
            ShowProblem(_session.Problem);
            _rows = _session.Rows(now);

            MoveList(() =>
            {
                if (_grid.RowCount != _rows.Count)
                {
                    _grid.RowCount = _rows.Count;
                    _grid.ClearSelection();
                }

                var visibleRows = _grid.DisplayedRowCount(false);
                if (visibleRows > 0 && _position.Follows(now))
                {
                    _grid.FirstDisplayedScrollingRowIndex = ListPosition.TopRow(_rows, visibleRows);
                }

                if (visibleRows > 0 && _showSelected)
                {
                    _showSelected = false;
                    ShowSelected(now, visibleRows);
                }

                ShowPosition();
            });

            _grid.Invalidate();
        }

        private void ShowSelected(DateTime now, int visibleRows)
        {
            var current = _grid.FirstDisplayedScrollingRowIndex;
            var top = ListPosition.TopRowShowing(_rows, _selectedCallsign, current, visibleRows);
            if (top != current)
            {
                _grid.FirstDisplayedScrollingRowIndex = top;
                _position.ScrolledByHand(now);
            }
        }

        private void OnTrackSelected(object sender, EventArgs e) => Select(MMI.SelectedTrack ?? MMI.SelectedGroundTrack);

        private void OnGroundTrackSelected(object sender, EventArgs e) => Select(MMI.SelectedGroundTrack ?? MMI.SelectedTrack);

        private void Select(Track track)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke((Action)(() => Select(track)));
                    return;
                }

                _selectedCallsign = track?.GetFDR(true)?.Callsign ?? track?.GetPilot()?.Callsign;
                _showSelected = true;
                if (Visible)
                {
                    ShowRows();
                }
            }
            catch (Exception ex)
            {
                ShowProblem(ex.Message);
            }
        }

        private void ShowProblem(string problem)
        {
            if (IsDisposed)
            {
                return;
            }

            _problem.Text = problem ?? string.Empty;
            _problem.Visible = problem != null;
        }

        /// <summary>Keeps our own moves from counting as manual scrolling.</summary>
        private void MoveList(Action move)
        {
            _movingList = true;
            try
            {
                move();
            }
            finally
            {
                _movingList = false;
            }
        }

        private void OnScrolledByHand(Action follow)
        {
            if (_movingList)
            {
                return;
            }

            try
            {
                _position.ScrolledByHand(DateTime.UtcNow);
                MoveList(follow);
            }
            catch (Exception ex)
            {
                ShowProblem(ex.Message);
            }
        }

        private void OnMouseWheel(object sender, MouseEventArgs e)
        {
            _scrollBar.Value -= Math.Sign(e.Delta) * WheelRows;
        }

        private void MoveToScrollBar()
        {
            if (_scrollBar.Value < _grid.RowCount && _grid.DisplayedRowCount(false) > 0)
            {
                _grid.FirstDisplayedScrollingRowIndex = _scrollBar.Value;
            }
        }

        /// <summary>Scroll bar units are rows.</summary>
        private void ShowPosition()
        {
            _scrollBar.PreferredHeight = Math.Max(1, _grid.RowCount);
            _scrollBar.ActualHeight = Math.Max(1, _grid.DisplayedRowCount(false));
            _scrollBar.Value = Math.Max(0, _grid.FirstDisplayedScrollingRowIndex);
        }

        private void OnCellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex < _rows.Count)
            {
                var row = _rows[e.RowIndex];
                e.Value = e.ColumnIndex == CallsignColumn ? row.Callsign : row.Ctot;
            }
        }

        private void OnRowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (e.RowIndex < _rows.Count && _rows[e.RowIndex].Callsign == _selectedCallsign)
            {
                var border = e.RowBounds;
                border.Width -= 1;
                border.Height -= 1;
                using (var pen = new Pen(Colours.GetColour(Colours.Identities.InteractiveText), SelectionBorder) { Alignment = PenAlignment.Inset })
                {
                    e.Graphics.DrawRectangle(pen, border);
                }
            }
        }

        private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _rows.Count)
            {
                return;
            }

            var background = Colours.Identities.WindowBackground;
            var text = Colours.Identities.GenericText;
            switch (_rows[e.RowIndex].State)
            {
                case SlotState.Open:
                    background = Colours.Identities.Jurisdiction;
                    break;
                case SlotState.Late:
                    background = Colours.Identities.WindowEmergency;
                    text = Colours.Identities.StripText; // GenericText is often dark red
                    break;
            }

            // Hide the grid's own selection.
            e.CellStyle.BackColor = e.CellStyle.SelectionBackColor = Colours.GetColour(background);
            e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Colours.GetColour(text);
        }
    }
}
