// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.ComponentModel.Composition;
using System.Windows.Forms;
using vatsys;
using vatsys.Plugin;
using VatsysEventSlot.Core;

namespace VatsysEventSlot
{
    [Export(typeof(IPlugin))]
    public sealed class EventSlotPlugin : IPlugin
    {
        private const string MenuName = "Event Slot";

        private readonly EventSession _session = new EventSession();
        private SlotListWindow _slotListWindow;
        private SettingsWindow _settingsWindow;

        public string Name => PluginInfo.DisplayName;

        public EventSlotPlugin()
        {
            try
            {
                AddMenuItem("Slot List", OpenSlotList);
                AddMenuItem("Settings", OpenSettings);
            }
            catch (Exception ex)
            {
                Report("Could not start: " + ex.Message);
            }
        }

        public void OnFDRUpdate(FDP2.FDR updated)
        {
        }

        public void OnRadarTrackUpdate(RDP.RadarTrack updated)
        {
        }

        private static void AddMenuItem(string text, Action open)
        {
            var item = new ToolStripMenuItem(text);
            item.Click += (s, e) =>
            {
                try
                {
                    open();
                }
                catch (Exception ex)
                {
                    Report(text + " could not open: " + ex.Message);
                }
            };
            MMI.AddCustomMenuItem(new CustomToolStripMenuItem(
                CustomToolStripMenuItemWindowType.Main,
                CustomToolStripMenuItemCategory.Custom,
                item)
            {
                CustomCategoryName = MenuName,
            });
        }

        private void OpenSlotList()
        {
            if (_slotListWindow == null || _slotListWindow.IsDisposed)
            {
                _slotListWindow = new SlotListWindow(_session);
            }

            WindowLayout.ShowOrBringForward(_slotListWindow);
        }

        private void OpenSettings()
        {
            if (_settingsWindow == null || _settingsWindow.IsDisposed)
            {
                _settingsWindow = new SettingsWindow(_session);
            }

            WindowLayout.ShowOrBringForward(_settingsWindow);
        }

        private static void Report(string message)
        {
            try
            {
                Errors.Add(new Exception(message), PluginInfo.DisplayName);
            }
            catch (Exception)
            {
                // An exception here would crash vatSys.
            }
        }
    }
}
