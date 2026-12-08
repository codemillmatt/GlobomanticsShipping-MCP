# Copilot instructions for Globomantics Shipping

## Stack

- ASP.NET Core Razor Pages on .NET 10.
- SQLite through `Microsoft.Data.Sqlite`. Do not add Entity Framework Core, Dapper, or another data-access library.
- xUnit tests in `GlobomanticsShipping.Tests`.

## MCP servers

- At session start, check whether tools from globomantics-internal, microsoft-learn, and context7 are available. Name any missing server in your first response. If you cannot determine availability, say that it is unverified. Available tools do not prove a successful connection.
- Use globomantics-internal for the database description and the business rules. Call get_business_rules before you build or change a feature. Call get_database_schema before you write SQL.
- Use Context7 for current third-party library documentation. Use Microsoft Learn for Microsoft platform documentation, including Microsoft.Data.Sqlite and ASP.NET Core.
- If the required server is unavailable, say so explicitly rather than assuming API behavior. Do not invent internal rules. Continue only with work that does not depend on the missing source.
- Do not send internal table names, rules, code, or credentials to Microsoft Learn or Context7.

## Data access

- Get connections from `ShippingDatabase`. Do not build connection strings in pages or services.
- Use parameterized SQL. Never put user input into SQL text.
- Keep SQL in service classes. Page models call services. Razor views never query the database.
- A feature that only reads data can open a read-only connection.
- Store times as UTC text in the format `yyyy-MM-ddTHH:mm:ss.fffZ`. Use `ShippingDatabase.FormatTimestamp` and `ParseTimestamp`.
- The database and its schema are supplied by IT outside this repository. Coordinate schema changes with IT.
- The app must not create or replace the database. See the root README for setup and reset steps.

## Code conventions

- Register services in `Program.cs` with constructor injection.
- Use `TimeProvider` for the current time so tests can fix it.
- Shipment references always start with `GBL-`, in data, links, tests, and messages.
- Keep provider codes exactly as the provider spells them. Compare codes case-insensitively.

## Tests

- Add tests for every new service and page behavior.
- Use `TestDatabase` for a fresh temporary database and `TestAppFactory` for page tests.
- Tests copy the external template and read its seed time from the matching JSON metadata. Set `GLOBOMANTICS_TEST_DATABASE` to an absolute template path when needed.
- Run `dotnet test GlobomanticsShipping.slnx` before you finish.
