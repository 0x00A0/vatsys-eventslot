// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using System;
using System.IO;
using System.Linq;
using VatsysEventSlot.Core;
using Xunit;

namespace VatsysEventSlot.Tests
{
    public class DataSourceTests
    {
        private const string TwoSources = @"{ ""data_sources"": [
            { ""name"": ""First"", ""link"": ""https://one.example/{event_code}/slots"", ""cid"": ""booking.user.cid"", ""ctot"": ""enter_at"" },
            { ""name"": ""Second"", ""link"": ""http://two.example/all"", ""cid"": ""cid"", ""ctot"": ""slot"" } ] }";

        [Fact]
        public void The_released_file_offers_VATCAN()
        {
            using var file = new StreamReader(typeof(DataSourceTests).Assembly.GetManifestResourceStream("sources.json"));
            var source = Assert.Single(DataSource.ReadFile(file.ReadToEnd()));

            Assert.Equal("VATCAN", source.Name);
            Assert.Equal("https://bookings.vatcan.ca/api/event/ABC", source.LinkFor("ABC"));
        }

        [Fact]
        public void Every_source_in_the_file_is_offered_in_order()
        {
            Assert.Equal(new[] { "First", "Second" }, DataSource.ReadFile(TwoSources).Select(s => s.Name));
        }

        [Fact]
        public void The_event_code_is_trimmed_and_escaped_in_the_link()
        {
            Assert.Equal("https://one.example/a%2Fb%3Fc/slots", DataSource.ReadFile(TwoSources)[0].LinkFor(" a/b?c "));
        }

        [Fact]
        public void A_link_without_the_placeholder_needs_no_event_code()
        {
            var sources = DataSource.ReadFile(TwoSources);

            Assert.True(sources[0].NeedsEventCode);
            Assert.False(sources[1].NeedsEventCode);
            Assert.Equal("http://two.example/all", sources[1].LinkFor(""));
        }

        [Theory]
        [InlineData("not json")]
        [InlineData("[]")]
        [InlineData("{}")]
        [InlineData(@"{ ""data_sources"": [] }")]
        [InlineData(@"{ ""data_sources"": [ 1 ] }")]
        [InlineData(@"{ ""data_sources"": [ { ""name"": ""A"", ""link"": ""https://a.example"", ""cid"": ""cid"" } ] }")]
        [InlineData(@"{ ""data_sources"": [ { ""name"": ""A"", ""link"": ""file:///c:/a.json"", ""cid"": ""cid"", ""ctot"": ""slot"" } ] }")]
        [InlineData(@"{ ""data_sources"": [ { ""name"": ""A"", ""link"": ""https://a.example"", ""cid"": ""cid"", ""ctot"": ""slot"" }, { ""name"": ""A"", ""link"": ""https://b.example"", ""cid"": ""cid"", ""ctot"": ""slot"" } ] }")]
        public void A_file_that_cannot_be_used_is_refused(string json)
        {
            Assert.Throws<FormatException>(() => DataSource.ReadFile(json));
        }

        [Fact]
        public void The_message_names_the_missing_field()
        {
            var error = Assert.Throws<FormatException>(() => DataSource.ReadFile(
                @"{ ""data_sources"": [ { ""name"": ""A"", ""link"": ""https://a.example"", ""cid"": ""cid"" } ] }"));

            Assert.Contains("ctot", error.Message);
        }
    }
}
