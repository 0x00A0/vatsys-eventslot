<div align="center">

# vatSys Event Slot

**An event slot plugin for vatSys**

**English** | [简体中文](README.zh-CN.md)

[![Build](https://github.com/0x00A0/vatsys-eventslot/actions/workflows/build.yml/badge.svg)](https://github.com/0x00A0/vatsys-eventslot/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/0x00A0/vatsys-eventslot?include_prereleases)](../../releases)
[![License: GPL v3 or later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)
[![.NET Framework 4.7.2](https://img.shields.io/badge/.NET%20Framework-4.7.2-512bd4.svg)](https://dotnet.microsoft.com/download/dotnet-framework/net472)
[![Language: C#](https://img.shields.io/badge/language-C%23-239120.svg)](src/VatsysEventSlot)

</div>

---

vatSys Event Slot is a [vatSys](https://virtualairtrafficsystem.com/) plugin that shows event slots.

[VATCAN bookings](https://bookings.vatcan.ca/) are supported out of the box. Other compatible booking systems can be added to the data source file (see [Add a data source](#add-a-data-source)).

![Settings window and slot list](docs/images/slot-list.png)

## Contents

- [Install](#install)
- [Use](#use)
- [Add a data source](#add-a-data-source)
- [Known limits](#known-limits)
- [Build from source](#build-from-source)
- [Contributing](#contributing)
- [License](#license)

## Install

Requirements: Windows and vatSys.

1. Download `VatsysEventSlot-<version>.zip` from the [releases page](../../releases).
2. Close vatSys.
3. Unzip it into your profile's plugin folder, so that you have:

   ```
   Documents\vatSys Files\Profiles\<Profile>\Plugins\VatsysEventSlot\VatsysEventSlot.dll
   Documents\vatSys Files\Profiles\<Profile>\Plugins\VatsysEventSlot\VatsysEventSlot.sources.json
   ```

4. You may need to open the file's Properties and tick **Unblock**.
5. Start vatSys. An **Event Slot** menu appears in the menu bar.

To remove the plugin, close vatSys and delete the `VatsysEventSlot` folder.

## Use

1. Open **Event Slot > Settings**, choose the data source, type the event code and press **Load**.
2. Optional, for ground controllers in a multi-airport event: in **Departures**, type the ICAO codes of the departure airports to show, separated by spaces.
3. Optional: in **CTOT window**, set when a flight turns green and when it turns red, in minutes from the CTOT.
4. Open **Event Slot > Slot List**.

| Row | Meaning (default `-5` to `+10`) |
|---|---|
| Normal | More than 5 minutes before the CTOT |
| Green | From 5 minutes before to 10 minutes after the CTOT |
| Red | More than 10 minutes after the CTOT |

- The list follows the green flights and keeps the next two below them visible. Scroll to see the others. It moves back by itself 30 seconds after you stop scrolling.
- A flight selected on the radar or ground display is also selected in the list, so it is easy to find.
- Pilots are matched by the CID of their booking and shown with the callsign they are connected with.
- A pilot appears once online and stays in the list after disconnecting. Loading an event clears the list.
- While the list is open, online pilots are refreshed every 60 seconds and bookings every 5 minutes.

## Add a data source

Data sources are listed in `VatsysEventSlot.sources.json`, next to `VatsysEventSlot.dll`. Add an entry to `data_sources` and restart vatSys. In this example, `My division` was added:

```json
{
  "data_sources": [
    {
      "name": "VATCAN",
      "link": "https://bookings.vatcan.ca/api/event/{event_code}",
      "cid": "cid",
      "ctot": "slot"
    },
    {
      "name": "My division",
      "link": "https://example.org/events/{event_code}/slots",
      "cid": "booking.user.cid",
      "ctot": "enter_at"
    }
  ]
}
```

| Field | Meaning |
|---|---|
| `name` | The name shown in the settings window |
| `link` | An `https://` or `http://` link. `{event_code}` is replaced by the event code. Without it, no event code is asked for |
| `cid` | Where the pilot's CID is in each entry. Dots lead into nested objects |
| `ctot` | Where the CTOT is in each entry: `1326`, or a date and time such as `2026-12-26T13:26:00Z` |

The link must answer with a JSON list. Entries without a CID are ignored.

## Known limits

- VATCAN times have no date. The plugin places the event on the nearest day, so an event loaded the evening before can look as if it had already passed.
- With **Departures** set, pilots who have not filed a flight plan are not listed, because they have no departure airport.

## Build from source

You need Windows, the [.NET SDK](https://dotnet.microsoft.com/download) 8 or later and an installed vatSys.

```
git clone https://github.com/0x00A0/vatsys-eventslot.git
cd vatsys-eventslot
dotnet build VatsysEventSlot.sln -c Release
```

The plugin and its data source file are written to `src\VatsysEventSlot\bin\Release\`. If vatSys is not in `C:\Program Files (x86)\vatSys\`, add `-p:VatSysDir=<install dir>` to the build command.

Run the tests:

```
dotnet test tests/VatsysEventSlot.Tests -c Release
```

## Contributing

Bug reports and pull requests are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md), the engineering standard for this repository, first.

## License

vatSys Event Slot is free software under the [GNU General Public License, version 3 or later](LICENSE), with the additional permission in [LICENSE-EXCEPTION](LICENSE-EXCEPTION) for linking with vatSys.

vatSys Event Slot is not affiliated with vatSys, VATSIM or VATCAN.
