# Operations database

The operations database is a SQLite file. Its default location is `Data/globomantics-operations.db`, set by `Operations:DatabasePath` in `appsettings.json`.

| File | Purpose |
|---|---|
| `schema.sql` | Creates every table and index. |
| `seed.sql` | Loads providers, their codes, exception playbooks, and starting shipments for a local copy. |
| `ShippingDatabase.cs` | Opens connections and creates the file from the two scripts when it is missing. |

## Tables

| Table | Contents |
|---|---|
| `providers` | Delivery providers we book with. |
| `provider_services` | The services each provider offers, with our service level and transit days. |
| `provider_status_mappings` | Each provider tracking code and the Globomantics Shipping status it means. |
| `shipments` | Booked shipments. References use the format `GBL-` followed by six digits. |
| `tracking_events` | Tracking updates exactly as the provider sent them. |
| `exception_playbooks` | Each type of delivery problem, its priority, and the recommended action from Operations. |
| `delivery_exceptions` | Delivery problems reported for shipments. A problem is open until it has a resolved time. |

All times are UTC text in the format `yyyy-MM-ddTHH:mm:ss.fffZ`.
Weights are whole grams.
Every connection turns on foreign keys.

## Changing the schema

1. Change `schema.sql` and, if needed, `seed.sql`.
2. Increase `PRAGMA user_version` at the top of `schema.sql`.
3. Delete your local database file so the app creates it again.
4. Run the tests.

The app does not migrate an existing file.
