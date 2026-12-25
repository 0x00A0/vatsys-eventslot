// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System.Collections.Generic;
using System.IO;
using System.Text;
using VatsysEventSlot.Core;

namespace VatsysEventSlot
{
    /// <summary>Reads and writes the files next to the DLL.</summary>
    internal static class PluginFiles
    {
        private const string DataSourcesName = "VatsysEventSlot.sources.json";
        private const string SettingsName = "VatsysEventSlot.settings.json";

        public static IReadOnlyList<DataSource> ReadDataSources()
        {
            return DataSource.ReadFile(ReadOrNull(DataSourcesName)
                ?? throw new FileNotFoundException(DataSourcesName + " is missing."));
        }

        public static PluginSettings ReadSettings()
        {
            return PluginSettings.Read(ReadOrNull(SettingsName));
        }

        public static void Save(PluginSettings settings)
        {
            File.WriteAllText(PathOf(SettingsName), settings.Write(), new UTF8Encoding(false));
        }

        private static string ReadOrNull(string name)
        {
            var path = PathOf(name);
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }

        private static string PathOf(string name)
        {
            return Path.Combine(Path.GetDirectoryName(typeof(PluginFiles).Assembly.Location), name);
        }
    }
}
