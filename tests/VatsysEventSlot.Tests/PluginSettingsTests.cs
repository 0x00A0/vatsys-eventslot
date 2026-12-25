// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.

using VatsysEventSlot.Core;
using Xunit;

namespace VatsysEventSlot.Tests
{
    public class PluginSettingsTests
    {
        [Fact]
        public void The_chosen_data_source_is_read_back()
        {
            Assert.Equal("A \"B\"", PluginSettings.Read(new PluginSettings { DataSource = "A \"B\"" }.Write()).DataSource);
        }

        [Fact]
        public void The_green_period_is_read_back()
        {
            var green = PluginSettings.Read(new PluginSettings { Green = GreenPeriod.ReadOrNull("-20", "-5") }.Write()).Green;

            Assert.Equal((-20, -5), (green.FromMinutes, green.ToMinutes));
        }

        [Theory]
        [InlineData(@"{ ""data_source"": ""VATCAN"" }")]
        [InlineData(@"{ ""green_from"": 10, ""green_to"": -5 }")]
        [InlineData("{ broken")]
        public void Without_a_usable_green_period_it_is_five_before_to_ten_after(string text)
        {
            var green = PluginSettings.Read(text).Green;

            Assert.Equal((-5, 10), (green.FromMinutes, green.ToMinutes));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("{ broken")]
        [InlineData("[]")]
        [InlineData(@"{ ""data_source"": {} }")]
        public void Settings_that_cannot_be_read_name_no_source(string text)
        {
            Assert.Equal("", PluginSettings.Read(text).DataSource);
        }
    }
}
