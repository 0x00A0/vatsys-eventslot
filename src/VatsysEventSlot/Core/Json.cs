// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace VatsysEventSlot.Core
{
    internal static class Json
    {
        /// <summary>Keeps dates as text. Throws FormatException on bad JSON.</summary>
        public static JToken Parse(string text)
        {
            try
            {
                using (var reader = new JsonTextReader(new StringReader(text ?? string.Empty)) { DateParseHandling = DateParseHandling.None })
                {
                    return JToken.ReadFrom(reader);
                }
            }
            catch (JsonException ex)
            {
                throw new FormatException("This is not valid JSON: " + ex.Message, ex);
            }
        }

        /// <summary>Empty if the path is missing.</summary>
        public static string TextAt(JToken item, string path)
        {
            return item is JObject && item.SelectToken(path) is JValue value
                ? Convert.ToString(value.Value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty
                : string.Empty;
        }
    }
}
