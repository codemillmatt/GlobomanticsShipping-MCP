# Globomantics Shipping

Globomantics Shipping books parcels with several delivery providers and shows where each one is.

Every provider uses its own codes. Harbor Post says `OUT_FOR_DELIVERY`, Greyvall Couriers says `OFD`. Globomantics Shipping translates each provider's service and tracking codes into its own service levels and statuses through a small adapter per provider.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run the app

```bash
dotnet run --project GlobomanticsShipping
```

Then open http://localhost:5080.

Shipments are stored in memory. The app loads the starting shipments when it starts, and restarting the app clears any changes.
Sample shipments and new bookings use references such as `GBL-104201`.

## MCP course starting state

The prepared database is `GlobomanticsShipping/Data/globomantics-operations.db`.
It contains test delivery problems and recommended actions for the planned delivery-exceptions panel.
The starting app does not contain that panel.
Booking and tracking still use the in-memory store.

The app includes `Microsoft.Data.Sqlite` for later panel development.
The `Operations:DatabasePath` setting identifies the test database.
Its path is relative to the app's content root.
Read the [database notes](GlobomanticsShipping/Data/README.md) for the test cases.

## Run the tests

```bash
dotnet test
```

## Project structure

```
GlobomanticsShipping/
  Providers/          one folder per delivery provider
    HarborPost/       adapter, service codes, tracking statuses
    Swiftline/
    HavsgrenLines/
  Shipments/          shipments, statuses, and the in-memory store
  Pages/              the Razor Pages UI
GlobomanticsShipping.Tests/    tests, mirroring the app's folders
```

The Providers page shows every code Globomantics Shipping understands and lists tracking codes it has received but cannot translate.
