# Copilot setup

This folder holds the team's Model Context Protocol (MCP) configuration and
Copilot instructions. MCP servers give Copilot access to reference information,
such as business rules and platform documentation.

- [`mcp.json`](mcp.json) defines all three server connections for this repository.
- [`copilot-instructions.md`](copilot-instructions.md) contains coding conventions,
  rules for choosing information sources, and guidance when a server is missing.

## Servers

- **`globomantics-internal`** supplies the database description and business rules.
  The GitHub Copilot App starts its local .NET tool package with `dnx`.
- **`microsoft-learn`** supplies Microsoft platform documentation through a hosted
  HTTP server. It requires no authentication.
- **`context7`** supplies current third-party library documentation through a hosted
  HTTP server. Access and usage limits depend on its authentication setup.

## Individual setup

Each team member needs to complete these steps on their machine:

1. Install the .NET 10 SDK. Make sure the GitHub Copilot App can find `dnx`.
2. Configure access to IT's NuGet feed containing `Globomantics.InternalMcp`
   version `1.0.1`. The shared `mcp.json` file does not configure that feed.
3. Check network access to Microsoft Learn and Context7.
4. Review [`.github/mcp.json`](mcp.json) before you trust repository servers.
   The internal server runs a local package, so only trust configuration you have
   reviewed.
5. Start a local session in this repository. Accept the folder-trust prompt if it
   appears and you trust the folder.
6. Complete any required Context7 authentication through the App. Keep credentials
   outside Git.

## How Copilot uses the servers

Copilot checks whether tools from all three servers are available at session
start. It names missing servers, or reports availability as unverified when it
cannot determine it. A tool appearing in the session does not prove that the
server connection works.

Before building or changing a feature, Copilot calls the internal server's
`get_business_rules` tool. Before writing SQL, it calls `get_database_schema`.
For Microsoft platform documentation, including `Microsoft.Data.Sqlite` and
ASP.NET Core, it uses Microsoft Learn. For current third-party library
documentation, it uses Context7.

If a required server is unavailable, Copilot must say so and continue only with
work that does not depend on that source. It must not invent internal rules or
assume undocumented API behavior.

Internal table names, business rules, code, and credentials must never be sent to
Microsoft Learn or Context7.
