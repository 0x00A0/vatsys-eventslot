// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System.Drawing;
using System.Windows.Forms;
using vatsys;

namespace VatsysEventSlot
{
    internal static class WindowLayout
    {
        public const int Margin = 12;
        public const int RowHeight = 26;

        public static void SetUp(BaseForm window, string title, string name, int clientWidth, int clientHeight)
        {
            window.Text = title;
            window.Name = name;
            window.AutoScaleMode = AutoScaleMode.None;
            window.HasMaximizeButton = false;
            window.HasMinimizeButton = false;
            window.HideOnClose = true;
            window.StartPosition = FormStartPosition.CenterScreen;
            window.ClientSize = new Size(clientWidth, clientHeight);
        }

        /// <summary>Owned by the main window. Otherwise it closes with whatever window was active.</summary>
        public static void ShowOrBringForward(Form window)
        {
            if (window.Visible)
            {
                window.Activate();
            }
            else
            {
                window.Show(MainWindow());
            }
        }

        public static T Add<T>(Control parent, T control, int x, int y, int width, string text = "")
            where T : Control
        {
            control.Location = new Point(x, y);
            control.Size = new Size(width, RowHeight);
            control.Text = text;
            parent.Controls.Add(control);
            return control;
        }

        public static TextLabel AddLine(Control parent, int x, int y, int width, string text = "")
        {
            return Add(parent, new TextLabel { AutoSize = false, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft }, x, y, width, text);
        }

        private static Form MainWindow()
        {
            foreach (Form open in Application.OpenForms)
            {
                if (open.GetType().Name == "MainForm")
                {
                    return open;
                }
            }

            return null;
        }
    }
}
