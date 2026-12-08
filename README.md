# Globomantics Shipping: Extending GitHub Copilot with MCP Servers

This is the demo app from the Pluralsight course
**[Extending GitHub Copilot with MCP Servers](https://www.pluralsight.com/courses/extending-github-copilot-mcp-servers)**.

The repo gives you everything you see on screen in the course, so you can poke around and run it
yourself: the Globomantics Shipping app, the sample database it reads, and the internal MCP server
that Globomantics IT "built" for its developers.

This README tells you what's here, where to find it, and how to get it running. It doesn't explain
MCP or walk through the demos. That's what the course is for, so go watch it!

> [!NOTE]
> Globomantics, its delivery providers, its people, and all of its data are made up for the course.

## Follow along with the course

The repo has two branches:

| Branch | What it holds |
|---|---|
| [`course-start`](https://github.com/codemillmatt/GlobomanticsShipping-MCP/tree/course-start) | The app the way it looks at the **start** of the course. It reads the SQLite database, but there's no `.github/mcp.json` and no Delivery exceptions panel yet. Start here if you want to follow along. |
| `main` | The app the way it looks at the **end** of the course, with everything the demos add. Use it to compare your work or to look around without building anything. |

To follow along:

1. Clone the repo and switch to the starting point:

   ```bash
   git clone https://github.com/codemillmatt/GlobomanticsShipping-MCP.git
   cd GlobomanticsShipping-MCP
   git switch course-start
   ```

2. Set up the database and the internal MCP server package. The steps under
   [What you need](#what-you-need), [Run the app](#run-the-app) and
   [Make the package available to `dnx`](#make-the-package-available-to-dnx) work the same on both
   branches. You only need to do them once.
3. Watch the course and work along clip by clip. Each clip picks up where the one before it left off.

Copilot doesn't write the same code twice, so your version of the feature won't match `main` line for
line. That's expected. To compare, commit your work and run `git diff main`, or switch to `main` to
see the finished app. The database lives outside the repo, so switching branches doesn't touch it.

## What's in this repo

```text
GlobomanticsShipping/            the Razor Pages app
GlobomanticsShipping.Tests/      the app's tests
.github/
  mcp.json                       the team's MCP server configuration (added in the course)
  copilot-instructions.md        instructions Copilot follows in this repo
  README.md                      the team's MCP setup guide (added in the course)
globomantics-it/                 everything "IT" hands to developers
  database/                      the SQLite database template and its metadata
  nuget/                         the internal MCP server, packaged and ready to run
  mcp-server/                    the internal MCP server's source code and tests
```

In the course story, the files under `globomantics-it/` live somewhere else in the company. The
database comes from IT, and the MCP server package sits on IT's private NuGet feed. They're in this
repo so you have one place to get everything.

## The app

Globomantics Shipping books parcels with three made-up delivery providers (Harbor Post, Greyvall
Couriers, and Havsgren Lines) and tracks them. Each provider uses its own service and tracking codes,
and the app translates them into its own service levels and statuses.

It's an ASP.NET Core Razor Pages app on .NET 10. It stores everything in a SQLite database through
`Microsoft.Data.Sqlite`.

| Page | Where it lives | What it shows |
|---|---|---|
| Shipments list | `Pages/Index.cshtml` | Every shipment, with tabs like **Needs attention** and **Delivered** |
| Shipment details | `Pages/Shipments/Details.cshtml` | The tracking timeline and the **Delivery exceptions** panel |
| Book shipment | `Pages/Shipments/New.cshtml` | The booking form |
| Providers | `Pages/Providers.cshtml` | Every provider code the app understands |

The rest of the app code is organized like this:

| Folder | What's in it |
|---|---|
| `GlobomanticsShipping/Data/` | `ShippingDatabase.cs`, which opens every database connection |
| `GlobomanticsShipping/Shipments/` | Shipment logic and storage, including `DeliveryExceptionStore.cs` |
| `GlobomanticsShipping/Providers/` | Provider service and tracking code translation |
| `GlobomanticsShipping.Tests/` | Tests, arranged in the same folders as the app |

## Where things are in the course

The first clip starts from `course-start` and the last clip ends at `main`. Here's where each clip's
work shows up in `main`.

### Module 1: Connect Copilot to development tools

| Clip | What to look at in this repo |
|---|---|
| Identify the tools a development task needs | The shipments on the **Needs attention** tab, and the delivery problems in the database |
| Install and use a 3rd party MCP server | Nothing in the repo. Microsoft Learn and Context7 get installed in the GitHub Copilot app itself |
| Configure an internal MCP server | `.github/mcp.json` and the `globomantics-internal` entry in it |
| Fix an MCP connection problem | The same `globomantics-internal` entry in `.github/mcp.json` |

### Module 2: Build and share an MCP-powered workflow

| Clip | What to look at in this repo |
|---|---|
| Build a feature using MCP servers | The Delivery exceptions panel: `Pages/Shipments/Details.cshtml`, `Shipments/DeliveryException.cs`, `Shipments/DeliveryExceptionStore.cs`, and their tests |
| Version the team's MCP configuration | `.github/mcp.json` (all three servers), `.github/copilot-instructions.md`, and `.github/README.md` |
| Reproduce an existing MCP setup in a fresh environment | The same three files, as a brand new teammate gets them |

These shipments in the sample data are good ones to look at in the Delivery exceptions panel:

| Shipment | What's in the sample data |
|---|---|
| `GBL-104203` | One open failed delivery attempt |
| `GBL-104204` | One open depot hold |
| `GBL-104211` | Two open problems and one resolved one |
| `GBL-104210` | One resolved problem and nothing open |
| `GBL-104201` | No problems at all |

## What you need

- The [.NET 10 SDK](https://dotnet.microsoft.com/download). It includes the `dnx` command too.
- The GitHub Copilot app and a GitHub account with Copilot. Your Copilot plan, or your
  organization's policies, need to allow MCP servers.
- Network access to NuGet, Microsoft Learn, and Context7.

## Run the app

### 1. Set up the database

The app doesn't create its own database. It reads a working copy from a `.globomantics-shipping`
folder in your home folder, and the tests read the template that sits next to it.

On macOS or Linux, run this from the root of the repo:

```bash
mkdir -p "$HOME/.globomantics-shipping"
cp -n globomantics-it/database/globomantics-operations-template.db "$HOME/.globomantics-shipping/"
cp -n globomantics-it/database/globomantics-operations-template.json "$HOME/.globomantics-shipping/"
cp -n globomantics-it/database/globomantics-operations-template.db "$HOME/.globomantics-shipping/globomantics-operations.db"
```

On Windows, run this in PowerShell from the root of the repo:

```powershell
$data = Join-Path $HOME ".globomantics-shipping"
New-Item -ItemType Directory -Path $data -Force | Out-Null
Copy-Item .\globomantics-it\database\globomantics-operations-template.db $data
Copy-Item .\globomantics-it\database\globomantics-operations-template.json $data
Copy-Item .\globomantics-it\database\globomantics-operations-template.db (Join-Path $data "globomantics-operations.db")
```

Keep the template and its `.json` file together, and don't change them. The tests rely on them.
`globomantics-operations.db` is your working copy, and any shipments you book go there.

### 2. Start it

```bash
dotnet run --project GlobomanticsShipping
```

Then open http://localhost:5080.

### 3. Run the tests

```bash
dotnet test GlobomanticsShipping.slnx
```

Each test works on its own temporary copy of the template, so the tests never touch your working
database.

### Start over with fresh data

Stop the app, then copy the template over your working copy. This throws away any shipments you
booked.

```bash
cp "$HOME/.globomantics-shipping/globomantics-operations-template.db" "$HOME/.globomantics-shipping/globomantics-operations.db"
```

## The Globomantics internal MCP server

This is the MCP server you see in the course as `globomantics-internal`. It gives Copilot two tools,
and neither one takes any input:

| Tool | What it returns |
|---|---|
| `get_database_schema` | A description of every table in the app's database. No data rows. |
| `get_business_rules` | The business rules for the app, as written by the Globomantics business analysts |

The server never opens the database. Both documents are built into the server, and you can read
them in `globomantics-it/mcp-server/fixtures/`.

It's a local **stdio** server written in C#. The GitHub Copilot app starts it for you with `dnx`,
so you never run it in a terminal yourself.

### Make the package available to `dnx`

In the course, the package comes from IT's private NuGet feed. Here you point NuGet at the
`globomantics-it/nuget` folder instead. It's just a folder on your machine, so nothing gets uploaded
and you don't need a NuGet server.
To set up a separate folder feed for yourself or your team, see
[Set up an internal NuGet feed](#set-up-an-internal-nuget-feed).

Run this once, from the root of the repo:

```bash
dotnet nuget add source "$PWD/globomantics-it/nuget" --name globomantics-internal
```

In PowerShell, use `"$PWD\globomantics-it\nuget"` for the path.

NuGet saves the folder's full path in your user settings, so leave the repo where it is. If you
move it, run `dotnet nuget remove source globomantics-internal` and add the source again.

### Connect it to GitHub Copilot

On `main`, `.github/mcp.json` already has this entry. On `course-start` there's no `mcp.json` yet,
because adding it is part of the course. The finished entry looks like this:

```json
"globomantics-internal": {
  "type": "stdio",
  "command": "dnx",
  "args": ["Globomantics.InternalMcp@1.0.1", "--yes", "--verbosity", "quiet"],
  "tools": ["get_database_schema", "get_business_rules"]
}
```

Open this repo in the GitHub Copilot app and start a local session. The app reads
`.github/mcp.json` and starts the server. To check it, ask Copilot to call `get_business_rules`,
then look at the tool call and its result.

The same file also defines the Microsoft Learn and Context7 servers from the course. Those are
hosted servers, so there's nothing to install for them. Context7 might ask you to sign in.

If you've already added Microsoft Learn or Context7 to the GitHub Copilot app yourself, that's fine.
The definitions in `.github/mcp.json` take precedence for this repo.

The course also uses the Playwright MCP server to check the finished feature in a browser. It
isn't in `.github/mcp.json`, so add it in the GitHub Copilot app if you want to follow along with
that part.

### If the server doesn't start

- Run `dotnet nuget list source` and check that `globomantics-internal` is there and points at the
  `globomantics-it/nuget` folder.
- Check that `dnx` runs in a terminal. If it doesn't, the GitHub Copilot app can't find it either.
- Check the package name and version in `.github/mcp.json`. They need to read exactly
  `Globomantics.InternalMcp@1.0.1`.
- In the GitHub Copilot app, open the repo's settings and scroll to the MCP servers section.
  `globomantics-internal` shows a green check when it's running and an X when it isn't. Hover
  over the X to see the error.

### Build the server yourself

You don't need to, but the source is all there if you want to look under the hood:

```bash
cd globomantics-it/mcp-server
dotnet test Globomantics.InternalMcp.slnx
```

If you change the server and want Copilot to use your version, bump the `<Version>` in
`Globomantics.InternalMcp/Globomantics.InternalMcp.csproj`, pack it into the same folder, and use
the new version in `.github/mcp.json`:

```bash
dotnet pack Globomantics.InternalMcp -c Release -o ../nuget
```

Use a new version number rather than repacking `1.0.1`. `dnx` keeps a cached copy of each version
it has run, and it keeps using that copy.

## Learn more

Everything in this repo is here to back up the course. To see how it all fits together, and why it
works the way it does, watch
**[Extending GitHub Copilot with MCP Servers](https://www.pluralsight.com/courses/extending-github-copilot-mcp-servers)**
on Pluralsight.

## Set up an internal NuGet feed

A folder can serve as an internal NuGet feed without running a NuGet server. For a team, use a
shared folder that each developer can access. Give developers read access and restrict write access
to the people who publish packages. A folder feed is not a hosted NuGet service.

1. Create a feed folder and copy the package into it. For a local feed, run this from the root of
   the repo on macOS or Linux:

   ```bash
   mkdir -p "$HOME/globomantics-nuget"
   cp globomantics-it/nuget/Globomantics.InternalMcp.1.0.1.nupkg "$HOME/globomantics-nuget/"
   ```

   On Windows, run this in PowerShell from the root of the repo:

   ```powershell
   New-Item -ItemType Directory -Path "$HOME\globomantics-nuget" -Force | Out-Null
   Copy-Item .\globomantics-it\nuget\Globomantics.InternalMcp.1.0.1.nupkg "$HOME\globomantics-nuget\"
   ```

   For a shared feed, copy the package into the shared folder instead.

2. Each developer adds the feed as a NuGet source. For the local folder above, run:

   ```bash
   dotnet nuget add source "$HOME/globomantics-nuget" --name globomantics-feed
   ```

   In PowerShell, use `"$HOME\globomantics-nuget"` for the path. For a shared feed, replace the
   path with the shared folder's path as seen from your machine. If `globomantics-feed` already
   exists, remove it with `dotnet nuget remove source globomantics-feed` before adding it again.

3. Run `dotnet nuget list source` and check that `globomantics-feed` points to your feed folder.
   The [Copilot setup above](#connect-it-to-github-copilot) can now use the package from that feed.

To publish a new version, copy its `.nupkg` file into the feed folder and update the version in
`.github/mcp.json`. Use a new version number so `dnx` doesn't reuse its cached copy.
