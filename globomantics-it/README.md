# Files from Globomantics IT

In the course story, these files come from Globomantics IT, not from the app's repository.
They're here so you can run everything from one place.

| Folder | What's in it |
|---|---|
| `database/` | The SQLite database template and its `.json` metadata. The app and its tests need both. |
| `nuget/` | `Globomantics.InternalMcp.1.0.1.nupkg`, the internal MCP server packaged as a .NET tool. Add this folder as a NuGet source so `dnx` can find it. |
| `mcp-server/` | The internal MCP server's C# source, its tests, and the two documents it serves (`fixtures/`). |

See the [main README](../README.md) for setup steps.
