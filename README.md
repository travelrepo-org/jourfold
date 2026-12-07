# Jourfold

A travel planner for Windows, macOS and Linux and for Android phones and tablets, built with Avalonia on the open TravelRepo format. Every trip is an ordinary folder with readable YAML files and full Git history, so it stays usable with or without Jourfold. GPL-3.0-or-later. Website: [jourfold.dev](https://jourfold.dev).

![Jourfold timetable with the Inbox open and an activity selected in the inspector](docs/screenshots/planning-light.png)

## What it does

- **Plan days on a timetable.** Drag across the grid to add an activity, drag blocks to move them and their lower edge to change the duration. All-day plans sit in a strip above the grid, and stays in a band of nights below it, so a night without a place to stay stands out. Times stay correct across timezones and daylight-saving changes.
- **Collect ideas first.** The Inbox holds activities without a time, notes and files. Drag them onto the timetable when you know when.
- **See the trip as a list or on a map.** The map works offline with coordinates you enter. A street map and address search from OpenStreetMap are available after you turn them on.
- **Keep the details together.** Bookings with references and their payments, costs in the trip's currency with a budget, split between travellers with who owes whom, tasks, files, people, places and collections. Drop a confirmation e-mail or PDF onto a booking and read it in Jourfold, without loading anything from the internet. Stays keep their check-in hours, cancellation deadline and practical details, and a bell reminds you of deadlines, tasks due and late arrivals.
- **See the weather where you will be.** After you turn weather on, each day and each activity shows its forecast, with climate averages for dates further ahead. Jourfold estimates which activities are outdoors and warns about rain, wind, heat or frost a few days before. Forecasts come from Open-Meteo, or MET Norway, the US National Weather Service or Visual Crossing with your own key.
- **Pack together.** Packing lists say who brings what: one person, a few people together, or everyone their own. Each person ticks off what they have packed, and a filter shows what nobody has taken yet.
- **Try alternatives.** Variants let you plan a cheaper or slower version, compare it day by day and merge the parts you like. Conflicts are resolved in plain language.
- **Record versions and share.** Create a version with a suggested description of what changed. Publish privately to GitHub or any Git server; Jourfold syncs in the background and merges compatible changes automatically.
- **Export** the plan as a PDF with an overview map and the attached confirmations, a printable web page, text or a calendar file, for everyone or one person and the days you choose. Packing lists go out as a PDF, text or CSV, also as one file per person.
- **Turn the trip into a photo book.** When [Jourfin](https://github.com/travelrepo-org/jourfin) is installed, "Create a photo book, slideshow or video with Jourfin…" in the trip's menu opens the trip there, at its current variant and latest version.
- **Plan with an AI assistant.** Assistants that support MCP, including local ones, can read and change a trip through Jourfold. Their changes are checked like your own and appear in the open trip within seconds. See [connecting a local AI assistant](docs/ai-assistants.md).

No account is needed and nothing leaves your computer unless you share a trip or turn on online maps or weather. Weather requests contain only coordinates rounded to about a kilometre. Copies from GitHub releases ask GitHub once a day whether there is a newer release, sending only the app version; you can turn that off in the notice or in Settings. There are no analytics.

| Library | Dark theme |
| --- | --- |
| ![Trip library with cover cards and a sample trip](docs/screenshots/library.png) | ![The same timetable in the dark theme](docs/screenshots/planning-dark.png) |

More captures, including the map, costs, a booking confirmation in the document window, Quick Add, settings and the About window, are in [docs/screenshots.md](docs/screenshots.md). They are taken from the real application with synthetic data.

What changed in each release is in [CHANGELOG.md](CHANGELOG.md).

## Install

Once a release is published, one command installs Jourfold for your user account.

Linux (x86-64 and ARM64) and macOS 14 or newer (Apple silicon and Intel), in a terminal:

```sh
curl -fsSL https://github.com/travelrepo-org/jourfold/releases/latest/download/install.sh | bash
```

Windows 10 and 11, in PowerShell:

```powershell
irm https://github.com/travelrepo-org/jourfold/releases/latest/download/install.ps1 | iex
```

The scripts pick the x64 or ARM64 build and verify the download against the release checksums. Run them again to update. [Installing Jourfold](docs/install.md) covers options, uninstalling and how to read the script before running it.

Android 10 or newer: download `jourfold-<version>-android.apk` from the [latest release](https://github.com/travelrepo-org/jourfold/releases/latest) on the phone and open it. [Installing Jourfold](docs/install.md#android) has the details, and [the mobile app documentation](docs/mobile.md) describes what the app does on the road. iPhone and iPad (iOS and iPadOS 15 or newer): download `jourfold-<version>-ios-unsigned.ipa` from the same release and install it with your Apple ID through a sideloading tool such as AltStore, SideStore or Sideloadly; [Installing Jourfold](docs/install.md#iphone-and-ipad) has the steps.

## Try it

The Linux archive includes the .NET runtime. See [testing on another Linux PC](docs/try-linux.md). On first start, choose **Explore a sample trip** to look around, or **Plan a trip** to start your own.

The [user guide](docs/user-guide.md) explains the main workflows.

## Development

Requires a .NET 10 SDK (any feature band; CI and releases use 10.0.404), Git and Python 3. Place TravelRepo at `../travelrepo` for workspace builds.

```sh
dotnet build Jourfold.sln
dotnet test Jourfold.sln
dotnet run --project src/Jourfold.Desktop
```

Builds for testing can show tools for developers and testers, such as a button that shows an example of the travel day's Live Update at once. They are off in every build, releases included, unless it is made with `-p:JourfoldDebugTools=true` (or the environment variable `JourfoldDebugTools=true`), for example `dotnet publish src/Jourfold.Android -c Release -r android-arm64 -p:JourfoldDebugTools=true`.

See [build and test instructions](docs/development.md), [release smoke checklist](docs/release-smoke.md), [provider setup](docs/providers.md) and [plugin API](docs/plugins.md).

This is an implementation build, not an accepted v1 release. [Acceptance status](docs/acceptance.md) records what has been verified and what remains.
