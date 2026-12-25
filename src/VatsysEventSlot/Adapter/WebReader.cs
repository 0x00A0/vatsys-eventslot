// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using VatsysEventSlot.Core;

namespace VatsysEventSlot
{
    internal static class WebReader
    {
        private static readonly HttpClient Http = CreateClient();

        /// <summary>Runs off the GUI thread. Exception messages are shown to the user.</summary>
        public static Task<T> ReadAsync<T>(string link, Func<string, T> read)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using (var response = await Http.GetAsync(link).ConfigureAwait(false))
                    {
                        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!response.IsSuccessStatusCode)
                        {
                            throw new FormatException(Reply.DescribeFailure((int)response.StatusCode, body));
                        }

                        return read(body);
                    }
                }
                catch (HttpRequestException ex)
                {
                    // The inner exception has the real reason.
                    throw new HttpRequestException(ex.GetBaseException().Message, ex);
                }
                catch (TaskCanceledException ex)
                {
                    throw new TimeoutException("The server did not answer in time.", ex);
                }
            });
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient(new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            })
            {
                Timeout = TimeSpan.FromSeconds(20),
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "VatsysEventSlot/" + typeof(WebReader).Assembly.GetName().Version.ToString(3));
            return client;
        }
    }
}
