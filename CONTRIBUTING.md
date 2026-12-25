# Contributing to vatSys Event Slot

vatSys Event Slot is developed and maintained for the long term. This document is the engineering standard for the whole repository. It applies to every contributor and every pull request, including the repository owner's own changes and changes written with AI assistance.

Where the code and this document disagree, this document wins and the code gets fixed. If you think a rule here is wrong, open a separate pull request that changes this document. Do not work around it inside a feature pull request.

## Contents

1. [Product principles](#1-product-principles)
2. [Reporting bugs and requesting features](#2-reporting-bugs-and-requesting-features)
3. [Development environment](#3-development-environment)
4. [The life of a change](#4-the-life-of-a-change)
5. [Branches and commits](#5-branches-and-commits)
6. [Pull requests and review](#6-pull-requests-and-review)
7. [Code structure](#7-code-structure)
8. [Rules for working inside vatSys](#8-rules-for-working-inside-vatsys)
9. [Coding standards](#9-coding-standards)
10. [Testing](#10-testing)
11. [Documentation](#11-documentation)
12. [Dependencies, data and code provenance](#12-dependencies-data-and-code-provenance)
13. [Privacy and security](#13-privacy-and-security)
14. [AI assistance](#14-ai-assistance)
15. [Versioning and releases](#15-versioning-and-releases)
16. [License](#16-license)

## 1. Product principles

vatSys Event Slot shows a controller the callsign and CTOT of the pilots who booked a slot for an event. The terms used here are defined in [GLOSSARY.md](GLOSSARY.md).

- **The plugin only reads.** It never sends anything on the network vatSys is connected to and never changes a flight, a strip or a label.
- **No authentication.** Data sources are read without a login, token or key. See [ADR 0001](docs/adr/0001-data-sources-are-read-without-authentication.md).
- **Not tied to one division.** A division's link or field names belong in its data source file, not in the code. The released file offers VATCAN.
- **The slot list stays minimal.** It shows callsign and CTOT. Everything the controller sets is in the settings window.
- **Colours come from vatSys.** Windows use the colours of the controller's profile and define none of their own.
- **A failure of the plugin never disturbs controlling.** When something fails, the plugin says so in its own window and vatSys keeps working.
- **No placeholders.** A button, field or menu item that has an appearance but no function is not merged.
- **Out of scope:** selecting a flight from the list, marks on labels or strips, export and desktop notifications.

## 2. Reporting bugs and requesting features

Use [GitHub Issues](../../issues).

A bug report includes:

- The vatSys version and the vatSys Event Slot version.
- Steps to reproduce, expected behaviour, actual behaviour.
- A screenshot when a plugin window or the connect window is involved.
- The relevant part of the vatSys error list when vatSys reported an error or crashed.

Do not post CIDs or names of real pilots in a public issue.

A feature request includes:

- What the controller sees and how they operate it.
- How it fits the principles in [section 1](#1-product-principles).

Do not open public issues for security or privacy problems. See [section 13](#13-privacy-and-security).

## 3. Development environment

- Windows. The plugin is x86, .NET Framework 4.7.2, and is loaded into the 32-bit vatSys process.
- [.NET SDK](https://dotnet.microsoft.com/download) 8 or later.
- vatSys, by default at `C:\Program Files (x86)\vatSys\`. If it is installed elsewhere, add `-p:VatSysDir=<install dir>` to the build command. Do not commit a local path into the project file.

Build:

```
dotnet build VatsysEventSlot.sln -c Release
```

Run all tests:

```
dotnet test tests/VatsysEventSlot.Tests -c Release
```

The tests compile the pure-logic sources only. They need no vatSys and run on any system.

To try the plugin, copy `src/VatsysEventSlot/bin/Release/VatsysEventSlot.dll` into `Documents\vatSys Files\Profiles\<Profile>\Plugins\VatsysEventSlot\` while vatSys is closed. Use a profile kept for development. Keep it separate from the profile you control with.

The slot list needs no vatSys connection: load an event and it fills from the public VATSIM data feed.

## 4. The life of a change

1. **Start with an issue.** Trivial changes such as typos are exempt. The issue says what problem is being solved.
2. **Write a specification for larger features.** If the change adds a window, changes the data source file or crosses layers, write the behaviour, edge cases and acceptance criteria in the issue. Start coding after the repository owner agrees.
3. **Split it.** Break a feature into pull requests that can each be merged and verified alone. `main` still works after each one.
4. **Test first.** Write a failing test, write the code that makes it pass, then tidy up. When fixing a bug, the first step is a test that reproduces it.
5. **Open a pull request, pass review, merge.**
6. **After merging,** close the issue and update the README and `GLOSSARY.md` where needed.

A decision that is hard to reverse is written as an ADR in `docs/adr/`. Examples: the format of the data source file, the boundary of a layer. An ADR states the context, the decision and the reason in one page or less.

## 5. Branches and commits

- `main` is the only long-lived branch. At any time it compiles, passes all tests and can be released.
- Create short-lived branches from `main`, named `type/short-description`, for example `feat/source-paths` or `fix/ctot-midnight`. Aim to merge a branch within a few days.
- Do not push directly to `main`. Every change goes through a pull request.
- Merge by squash, so `main` keeps a linear history. When a branch falls behind, rebase it onto `main`. Do not merge `main` into it.
- Do not rewrite public history that has already been pushed.

Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/) and fit on one line:

```
<type>: <what was done>
```

| Type | Used for |
|---|---|
| `feat` | A new feature the user can notice |
| `fix` | A bug fix |
| `refactor` | Restructuring that does not change behaviour |
| `test` | Adding or changing tests only |
| `docs` | Documentation only |
| `chore` | Build, CI, dependencies, housekeeping |
| `task` | One-off work that fits none of the above |

Mark an incompatible change with `!` after the type, for example `feat!: rename the data source fields`, and explain the migration in the pull request.

Each commit does one thing, compiles on its own and passes the tests on its own.

## 6. Pull requests and review

The pull request title becomes the commit message after merging, so write it in the format above. Fill in the [template](.github/pull_request_template.md). The body says what changed and why, and how it was tested. Add screenshots for a window change, and notes for the reviewer where they help.

Before opening a pull request, check for yourself:

- [ ] It does one thing. Unrelated tidying goes in another pull request.
- [ ] The build has no errors and no new warnings.
- [ ] All tests pass. New behaviour has tests. A fixed bug has a regression test.
- [ ] Changes to runtime behaviour in vatSys were verified in vatSys, and the pull request describes what was checked.
- [ ] It follows [section 1](#1-product-principles) and [section 8](#8-rules-for-working-inside-vatsys).
- [ ] No CID or name of a real pilot is in the code, the tests or the pull request text.
- [ ] The documentation is updated.

Size: a reviewer should be able to read a pull request within half an hour. That is usually no more than four hundred changed lines. Split anything larger.

Review:

- Merging needs approval from one code owner. See [CODEOWNERS](.github/CODEOWNERS). A pull request with failing CI is not merged.
- The reviewer checks that the behaviour is right, that the tests prove the behaviour, what happens when a request fails, that nothing is duplicated, and whether someone can understand the code six months from now.
- Review comments separate what must change from suggestions. A required change comes with a reason.
- The author answers every comment. Disagreement is discussed. If it is not resolved, the repository owner decides.
- Do not merge code you do not understand. Do not approve code you do not understand.

## 7. Code structure

The code has two layers, one folder each under `src/VatsysEventSlot/`. Dependencies point inward only.

| Layer | Contains | May reference |
|---|---|---|
| `Core` (pure logic) | Reading the data source file and replies, giving CTOTs their dates, joining bookings with online pilots, the state of a flight, the position of the list | The .NET base library, Newtonsoft.Json |
| `Adapter` | The plugin entry class, windows, web requests, file reading and writing | `Core`, public vatSys types, WinForms |

- `Core` does not reference vatSys or WinForms, does not read files, does not open connections and does not read the system clock. `Adapter` passes all of that in. This lets it run in ordinary unit tests on any system.
- Every decision that can live in `Core` lives there. `Adapter` fetches data, calls `Core` and shows the result.
- A module exposes only what it needs to expose. Everything else is `internal` or `private`.
- Modules do not reach into each other's internal state. Shared things go behind an explicit interface.
- The entry class only wires things together. Decisions are not written in the entry class.
- One piece of knowledge is written once. If two places need the same lookup, rule or parsing step, they share one implementation.
- No source or test file is longer than 500 lines. A file that gets close is split along a real responsibility: a type of its own, with its own reason to change. One class cut across several files only to shorten them is not a split.

## 8. Rules for working inside vatSys

An unhandled exception inside vatSys ends the process. A crash while a controller is on position is the most expensive failure this project can cause.

- **Public API only.** The plugin uses the public vatSys plugin API and public vatSys controls. It uses no reflection on vatSys members and no patches. A change that needs either starts with an issue and the repository owner's agreement.
- **Contain exceptions.** Every method vatSys or WinForms calls, including event handlers and timer ticks, catches exceptions at its outermost level.
- **Respect threads.** Requests and parsing run away from the GUI thread. Windows and the event session are used on the GUI thread only.
- **Ask only while it is seen.** The event refreshes only while the slot list is open.

## 9. Coding standards

- Follow the [.NET coding conventions](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions) and naming rules. Identifiers are in English.
- Comments explain why the code does something. They do not repeat what the code does.
- The build stays at zero warnings. Do not silence warnings with `#pragma` or project settings. When it is truly necessary, write the reason next to it.
- No empty `catch`. If you catch, report it or write why it can be ignored. Catch only exception types you can handle. The outermost guard described in [section 8](#8-rules-for-working-inside-vatsys) is the exception.
- No magic numbers. Ports, time limits and window sizes get names.
- Put the unit in the name, for example `timeoutSeconds`.
- Time is always UTC and is passed in from the outer layer, which makes it testable.
- Keep methods short. One method does one thing. Split when nesting goes deeper than three levels.
- No commented-out code and no code that nothing calls. History is in git.
- No duplicated code. When the same logic appears a second time, extract it before the pull request is opened.
- Plugin windows are built from the shared layout and from vatSys's own controls where one fits, so they look like vatSys's own windows.
- Code, documents and text shown to controllers use the terms in [GLOSSARY.md](GLOSSARY.md) and avoid the words it lists as avoided.
- Write the simplest implementation that meets the requirement. Do not add an abstraction before it has a second user. Do not add switches for imagined future needs.

## 10. Testing

- **Changed behaviour has tests.** A new feature has tests that prove it works as specified. A bug fix has a test that proves the bug is gone.
- **Tests go in at these seams**, all in `Core`:
  - **The data source file.** File text in, data sources or a reason out.
  - **Replies.** The text a server sent in, bookings or online pilots out.
  - **The schedule.** CTOTs and a current time in, full times out.
  - **The slot list.** Bookings, online pilots and a current time in, rows with their state out.
  - **The list position.** Rows, a current time and scrolling by hand in, the top row out.
- **Tests check behaviour, not implementation.** Give input through the public entry point and look at the output. A refactor should not turn tests red.
- **Tests are deterministic.** No network, no files, no dependence on the current time or on execution order.
- **Fixtures are synthetic.** Callsigns and CIDs in a test are invented.
- **Cover the edges.** Times that cross midnight, times that cannot be read, entries without a CID, two bookings for one pilot and pilots who disconnect are all common.
- **A test name states the scenario and the expectation.** Reading the name tells you which rule broke.
- **The adapter** is verified by hand in a real vatSys. Write what was verified in the pull request.
- CI runs all tests and builds the plugin on every pull request. A failing pull request is not merged.

Do not chase a coverage number. Do not commit tests without assertions.

## 11. Documentation

- [README.md](README.md): what vatSys Event Slot is, how to install it, how to use it, how to add a data source and what the limits are. [README.zh-CN.md](README.zh-CN.md) is its Chinese translation and changes with it. It describes only behaviour that exists.
- [GLOSSARY.md](GLOSSARY.md): the terms this project uses. Code, documentation and issues use the same word for the same thing. Add a new term here first.
- `docs/adr/`: decisions that are hard to reverse, one page each, numbered in order.
- All other repository documents are in English.
- Release notes are generated from pull request titles, so a title should make sense to a user.

`docs/` holds finished documents written for the people who use or maintain vatSys Event Slot. Working notes, research dumps, plans, progress logs and other intermediate output of AI tools do not go in `docs/`.

Personal IDE settings and the configuration and memory files of AI tools are not committed.

## 12. Dependencies, data and code provenance

Dependencies:

- A new third-party dependency needs a pull request that explains why it is needed, what its license is and whether it is maintained. Do not add a dependency for something a few dozen lines of code can do.
- The plugin is one DLL. vatSys loads every DLL in the plugin folder as a plugin, so a dependency is not shipped beside it.
- Dependency versions are pinned. No floating versions. Upgrading a dependency is its own pull request.
- vatSys assemblies are referenced at compile time only, through the `VatSysDir` build property. This includes the Newtonsoft.Json that vatSys ships. They are not distributed with the plugin and not committed to the repository.

Data:

- The data source file and every reply are untrusted input. Text that is truncated, malformed or not what it claims to be produces a message and never a crash.
- A change to the data source file keeps older files readable, or is marked as incompatible and explained in the pull request.

Code provenance:

- Commit only code you wrote yourself, or code under a license compatible with the GNU GPL version 3 with its origin stated.
- Do not copy code from other plugins or projects whose license does not allow it. A plugin with no license and a proprietary plugin are both in that group. You may learn how they behave.
- Decompiled vatSys code is used only to understand behaviour. Do not paste it into the repository.

## 13. Privacy and security

- The plugin requests two things: the link of the chosen data source and the public VATSIM data feed. It sends no information about the controller beyond what any web request carries.
- No telemetry, no automatic updates, no remote switches.
- CIDs are personal data. They stay in memory, and they are not written to disk or to error messages.
- The plugin does not execute code read from the network.
- Report a security or privacy problem through GitHub's private vulnerability reporting, or contact the repository owner privately. Do not open a public issue.

## 14. AI assistance

You may use AI to help write code and documentation. The person who submits a change is responsible for every line of it, exactly as if they had typed it.

- You can explain why every change in your pull request is written the way it is. If you cannot explain it, do not submit it.
- Code written by AI needs tests and needs verification in vatSys, like any other code.
- AI tools tend to invent vatSys members and reply fields. Check both against the real assembly and a real reply before submitting.
- AI tools tend to write the same logic twice. Read the change for duplication before submitting.
- Do not let AI generate bulk changes that you have not read one by one.
- AI tool configuration, prompts and memory files stay on your machine and are not committed.

## 15. Versioning and releases

Version numbers follow [Semantic Versioning](https://semver.org/) and are derived by MinVer from `v*` tags:

- **Major**: incompatible changes, such as a data source file that has to be rewritten.
- **Minor**: new features that are backward compatible.
- **Patch**: fixes that are backward compatible.

CI is defined in [.github/workflows/build.yml](.github/workflows/build.yml). It runs the tests and builds the plugin against the official vatSys installer on pushes to `main` and on pull requests.

Releases are made by the repository owner:

1. Confirm that CI passes on `main` and that every change since the last release was verified in vatSys.
2. Tag `main` and push the tag, for example `git tag v0.2.0` then `git push origin v0.2.0`.
3. Check the generated release notes and add migration steps for incompatible changes.

A release is a zip that unpacks into a profile's `Plugins` folder. It holds `VatsysEventSlot\VatsysEventSlot.dll` and `VatsysEventSlot\VatsysEventSlot.sources.json`.

If a released version has a problem, release a new patch version. Do not delete or move an existing tag.

## 16. License

By contributing you agree that your contribution is released under the [GNU General Public License, version 3 or later](LICENSE), with the additional permission in [LICENSE-EXCEPTION](LICENSE-EXCEPTION), and you confirm that you have the right to submit it.

Every new source file starts with this header, with the year the file was created:

```csharp
// Copyright (C) 2026 Xinrui WAN
// This file is part of vatSys Event Slot, licensed under the GNU GPL v3 or later,
// with the additional permission in LICENSE-EXCEPTION.
```

Use the comment syntax of the language of the file. Files that cannot hold a comment, such as JSON, need no header. Do not remove or change the header of an existing file.
