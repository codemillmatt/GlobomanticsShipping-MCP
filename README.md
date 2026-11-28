# Globomantics Shipping

> [!IMPORTANT]
> This repository is the demo app for the
> [GitHub Copilot in Practice](https://github.com/codemillmatt/github-copilot-in-practice) course.
> Change it only as part of that course. Do not send pull requests or other updates
> that are not for the course.

The [Copilot team guidance](.github/README.md) is a completed course artifact. It
shows team members how to use Copilot and is intentionally kept as course material.

## Quick start

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Set up the database. See [Set up the database](#set-up-the-database).
3. Run the app: `dotnet run --project GlobomanticsShipping`
4. Open http://localhost:5080.
5. Run the tests: `dotnet test GlobomanticsShipping.slnx`

## About the app

Globomantics Shipping books parcels with Harbor Post, Greyvall Couriers, and Havsgren Lines
and shows their progress.
The app uses a SQLite operations database supplied by IT.

Each provider uses its own codes. Harbor Post says `OUT_FOR_DELIVERY`;
Greyvall Couriers says `OFD`. The app translates provider service and tracking
codes into its own service levels and statuses. The database holds these translations.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- The database template and metadata files from IT

## Set up the database

1. Get these two files from IT:
   - `globomantics-operations-template.db`
   - `globomantics-operations-template.json`
2. Create a `.globomantics-shipping` folder in your home folder.
3. Put both files in that folder. Keep them unchanged: the tests use them.
4. Copy `globomantics-operations-template.db` in the same folder. Name the copy `globomantics-operations.db`.

On macOS or Linux, you can use the commands below. First, set `SOURCE_DIR` to the
folder that contains the two files from IT. These commands do not overwrite existing files.
If a destination file already exists, check it before you continue.

```bash
SOURCE_DIR="/path/to/files/from-it"
mkdir -p "$HOME/.globomantics-shipping"
cp -n "$SOURCE_DIR/globomantics-operations-template.db" "$HOME/.globomantics-shipping/globomantics-operations-template.db"
cp -n "$SOURCE_DIR/globomantics-operations-template.json" "$HOME/.globomantics-shipping/globomantics-operations-template.json"
cp -n "$HOME/.globomantics-shipping/globomantics-operations-template.db" "$HOME/.globomantics-shipping/globomantics-operations.db"
```

The default working database is `~/.globomantics-shipping/globomantics-operations.db`.
On Windows, `~` means your user profile folder. You can also set `Operations:DatabasePath`
to an absolute path, a path starting with `~/`, or a path relative to the app content root.
The app opens the working copy. It does not create or replace a missing database.

To reset the working data, stop the app. Save a copy of `globomantics-operations.db`
if you need its bookings. Then replace only that working file with a new copy of the
template, named `globomantics-operations.db`. Do not change the template or its JSON file.

If an older copy of the app made `GlobomanticsShipping/Data/globomantics-operations.db`,
stop the app and any other process that uses that file. Move it outside the repository
to preserve its data. Do not overwrite another file. If SQLite left `-wal` or `-shm`
files, keep them with that database or ask IT for help before you move it.

The database schema and seed scripts are not in this repository. For schema details,
use the internal MCP server. See [database notes](GlobomanticsShipping/Data/README.md).

## Run the app

After you set up the database, run:

```bash
dotnet run --project GlobomanticsShipping
```

Then open http://localhost:5080. Bookings remain in the working database when you restart the app.

## Run the tests

```bash
dotnet test GlobomanticsShipping.slnx
```

Each test uses a separate temporary copy of the template. Tests do not change the template
or the working database. They read the seed time from the JSON file. If the template is
elsewhere, set `GLOBOMANTICS_TEST_DATABASE` to its absolute path. Its matching JSON file
must be in the same folder and have the same name, with `.json` instead of `.db`.

## Project structure

```text
GlobomanticsShipping/
  Data/               database connection code
  Providers/          provider service and tracking code logic
  Shipments/          shipment logic and storage
  Pages/              the Razor Pages UI
GlobomanticsShipping.Tests/    tests, mirroring the app's folders
```

The Providers page shows every code the app understands. It also lists tracking codes
that the app received but cannot translate.

The shipment details page includes a read-only Delivery exceptions panel. It shows
unresolved delivery problems, most urgent first, with the recommended next action
supplied by Operations. Problems with the same urgency are shown newest first.
Only Operations can record a resolution; tracking status does not resolve a problem.
When no open problems exist, the panel says "No unresolved delivery problems."
If problem information cannot be loaded, it shows an unavailable message instead,
while shipment details and tracking remain visible.
