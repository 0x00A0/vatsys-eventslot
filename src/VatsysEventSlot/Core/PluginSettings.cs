// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using Newtonsoft.Json.Linq;

namespace VatsysEventSlot.Core
{
    internal sealed class PluginSettings
    {
        private const string DataSourceField = "data_source";
        private const string GreenFromField = "green_from";
        private const string GreenToField = "green_to";

        /// <summary>Last used source, or empty.</summary>
        public string DataSource { get; set; } = string.Empty;

        public GreenPeriod Green { get; set; } = GreenPeriod.Default;

        /// <summary>Falls back to defaults if the file is missing or broken.</summary>
        public static PluginSettings Read(string text)
        {
            try
            {
                var saved = Json.Parse(text);
                return new PluginSettings
                {
                    DataSource = Json.TextAt(saved, DataSourceField),
                    Green = GreenPeriod.ReadOrNull(Json.TextAt(saved, GreenFromField), Json.TextAt(saved, GreenToField)) ?? GreenPeriod.Default,
                };
            }
            catch (FormatException)
            {
                return new PluginSettings();
            }
        }

        public string Write()
        {
            return new JObject
            {
                [DataSourceField] = DataSource,
                [GreenFromField] = Green.FromMinutes,
                [GreenToField] = Green.ToMinutes,
            }.ToString();
        }
    }
}
