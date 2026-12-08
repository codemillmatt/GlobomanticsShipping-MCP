# Operations database

IT supplies the SQLite database. This repository does not contain its schema or seed scripts.
Use the internal MCP server for schema details.

Put `globomantics-operations-template.db` and `globomantics-operations-template.json`
in `~/.globomantics-shipping`. Keep both files unchanged. Copy the template database to
`globomantics-operations.db` in the same folder. The app opens that working copy.
It does not create or replace it. Bookings remain in the working copy when the app restarts.

`Operations:DatabasePath` selects the working database. It accepts an absolute path,
a path starting with `~/`, or a path relative to the app content root.
`ShippingDatabase.cs` opens connections and checks the file at startup.

To reset the working copy, stop the app. Save a copy if you need its data. Replace it
with a new copy of the template named `globomantics-operations.db`. Do not overwrite
the template or its metadata. The tests use temporary copies of the template, not the
working database. See the [main README](../../README.md) for setup and test instructions.

Coordinate database changes with IT. The app does not migrate an existing database.
