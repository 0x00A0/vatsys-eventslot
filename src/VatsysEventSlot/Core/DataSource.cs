// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace VatsysEventSlot.Core
{
    /// <summary>Where bookings come from and which fields to read.</summary>
    internal sealed class DataSource
    {
        private const string EventCodePlaceholder = "{event_code}";

        private readonly string _link;

        public DataSource(string name, string link, string cidPath, string ctotPath)
        {
            Name = name;
            _link = link;
            CidPath = cidPath;
            CtotPath = ctotPath;
        }

        public string Name { get; }

        public string CidPath { get; }

        public string CtotPath { get; }

        public bool NeedsEventCode => _link.Contains(EventCodePlaceholder);

        public string LinkFor(string eventCode)
        {
            return _link.Replace(EventCodePlaceholder, Uri.EscapeDataString(eventCode.Trim()));
        }

        /// <summary>Throws FormatException if the file is invalid.</summary>
        public static IReadOnlyList<DataSource> ReadFile(string text)
        {
            if (!(Json.Parse(text) is JObject root) || !(root["data_sources"] is JArray entries) || entries.Count == 0)
            {
                throw new FormatException("The file needs a \"data_sources\" list with at least one entry.");
            }

            var sources = entries.Select(Read).ToList();
            var repeated = sources.GroupBy(s => s.Name).FirstOrDefault(g => g.Count() > 1);
            if (repeated != null)
            {
                throw new FormatException("Two data sources are named \"" + repeated.Key + "\".");
            }

            return sources;
        }

        private static DataSource Read(JToken entry)
        {
            var name = Required(entry, "name");
            var link = Required(entry, "link");
            if (!Uri.TryCreate(link.Replace(EventCodePlaceholder, "x"), UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            {
                throw new FormatException("The link of \"" + name + "\" must start with https:// or http://.");
            }

            return new DataSource(name, link, RequiredPath(entry, "cid"), RequiredPath(entry, "ctot"));
        }

        private static string RequiredPath(JToken entry, string field)
        {
            var path = Required(entry, field);
            try
            {
                new JObject().SelectToken(path);
                return path;
            }
            catch (JsonException ex)
            {
                throw new FormatException("\"" + path + "\" is not a usable path for \"" + field + "\".", ex);
            }
        }

        private static string Required(JToken entry, string field)
        {
            var value = Json.TextAt(entry, field).Trim();
            if (value.Length == 0)
            {
                throw new FormatException("A data source has no \"" + field + "\".");
            }

            return value;
        }
    }
}
