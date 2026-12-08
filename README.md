# Globomantics Shipping

> **You're on the `course-start` branch.** This is the app as it looks at the start of the
> Pluralsight course [Extending GitHub Copilot with MCP Servers](https://www.pluralsight.com/courses/extending-github-copilot-mcp-servers).
> It has no `.github/mcp.json` and no Delivery exceptions panel yet. The `main` branch has the
> finished app.
>
> The "files from IT" mentioned below are already in this repo, in
> [`globomantics-it/`](globomantics-it/README.md):
>
> - **Database:** from the repo root, set `SOURCE_DIR="$PWD/globomantics-it/database"` in the setup commands below.
> - **Internal MCP server:** from the repo root, run
>   `dotnet nuget add source "$PWD/globomantics-it/nuget" --name globomantics-internal`
>   so `dnx` can find `Globomantics.InternalMcp` when the course connects it.
>
> The [README on `main`](https://github.com/codemillmatt/GlobomanticsShipping-MCP#follow-along-with-the-course)
> has the full setup, Windows commands and troubleshooting.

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
