# Globomantics Shipping

Globomantics Shipping books parcels with several delivery providers and shows where each one is.

Every provider uses its own codes. Harbor Post says `OUT_FOR_DELIVERY`, Greyvall Couriers says `OFD`. Globomantics Shipping translates each provider's service and tracking codes into its own service levels and statuses. The operations database holds those translations, so a new provider or a new code is a data change, not a code change.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run the app

```bash
dotnet run --project GlobomanticsShipping
```

Then open http://localhost:5080.

## Operations database

The app stores providers, shipments, tracking events, and delivery problems in a SQLite database.
The `Operations:DatabasePath` setting gives its location. The path is relative to the app's content root.

If the database file does not exist, the app creates it when it starts.
It runs `Data/schema.sql` and then `Data/seed.sql`.
The seed data gives a local copy realistic shipments, with times relative to the moment the database is created.
Bookings you make are kept when you restart the app.

To start again with fresh data, stop the app and delete the database file:

```bash
rm GlobomanticsShipping/Data/globomantics-operations.db
```

The database file is not in source control. Read the [database notes](GlobomanticsShipping/Data/README.md) for the tables.

## Run the tests

```bash
dotnet test GlobomanticsShipping.slnx
```

Each test creates its own temporary database. The tests do not touch your local database file.

## Project structure

```
GlobomanticsShipping/
  Data/               schema, seed data, and database creation
  Providers/          providers and their service and tracking codes
  Shipments/          shipments, statuses, and the shipment store
  Pages/              the Razor Pages UI
GlobomanticsShipping.Tests/    tests, mirroring the app's folders
```

The Providers page shows every code Globomantics Shipping understands and lists tracking codes it has received but cannot translate.
