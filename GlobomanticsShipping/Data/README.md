# Test database for the course

`globomantics-operations.db` contains test delivery problems and their playbooks.
Each playbook gives the team's recommended action for a problem type.
These are test records, not production records.
The database supports the planned delivery-exceptions panel.
The panel does not exist in this starting app.

The app includes `Microsoft.Data.Sqlite` and the `Operations:DatabasePath` setting.
When you add data access, resolve that path against the app's content root.
Open the database read-only.
Do not replace the in-memory shipment store.

| Shipment | Test data |
|---|---|
| GBL-104203 | One failed delivery attempt remains unresolved. |
| GBL-104204 | One depot hold remains unresolved. |
| GBL-104211 | Two problems remain unresolved. One problem is resolved. |
| GBL-104210 | The only problem is resolved. |
| GBL-104201 | This shipment has no problems. |

The internal MCP server reads this database's structure, not its shipment rows.
Its separate development-rules tool specifies which problems to show, their order, and their recommended actions.
The server helps during development.
The app runs without it.

Shipment references start with `GBL-` in the database and the in-memory store.
The test database uses fixed dates.
The tracking samples still use times relative to app startup.
