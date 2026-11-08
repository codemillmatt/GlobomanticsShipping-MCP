using System.Text.Json;
using GlobomanticsShipping.Data;

namespace GlobomanticsShipping.Tests.Support;

internal static class DeliveryExceptionTestData
{
    public static void Seed(ShippingDatabase database, DateTimeOffset now)
    {
        Execute(database, """
            DELETE FROM delivery_exceptions;
            INSERT INTO exception_playbooks (exception_code, problem_label, recommended_action, priority)
            VALUES ('TEST_URGENT', 'Urgent test problem', 'Exact urgent playbook text.', 1),
                   ('TEST_NORMAL', 'Normal test problem', 'Exact normal playbook text.', 2),
                   ('TEST_LOW', 'Low test problem', 'Exact low playbook text.', 3);
            INSERT INTO delivery_exceptions
                (exception_id, shipment_reference, exception_code, details, reported_at_utc, resolved_at_utc)
            VALUES (900001, 'GBL-104201', 'TEST_URGENT', 'Old open report', $old, NULL),
                   (900002, 'GBL-104201', 'TEST_NORMAL', 'Normal report', $normal, NULL),
                   (900003, 'GBL-104201', 'TEST_URGENT', 'Newer urgent report', $urgent, NULL),
                   (900004, 'GBL-104201', 'TEST_LOW', 'Newest low priority report', $low, NULL),
                   (900005, 'GBL-104201', 'TEST_URGENT', 'Resolved report', $normal, $low),
                   (900006, 'GBL-104211', 'TEST_URGENT', 'Other shipment report', $low, NULL);
            """,
            ("$old", ShippingDatabase.FormatTimestamp(now.AddDays(-20))),
            ("$normal", ShippingDatabase.FormatTimestamp(now.AddHours(-2))),
            ("$urgent", ShippingDatabase.FormatTimestamp(now.AddDays(-1))),
            ("$low", ShippingDatabase.FormatTimestamp(now.AddMinutes(-1))));
    }

    public static void Execute(ShippingDatabase database, string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        command.ExecuteNonQuery();
    }

    public static string Snapshot(ShippingDatabase database)
    {
        using var connection = database.OpenReadOnly();
        var rows = new List<string>();
        foreach (var table in new[] { "shipments", "tracking_events", "delivery_exceptions", "exception_playbooks" })
        {
            rows.Add(table);
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT * FROM {table} ORDER BY 1";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var values = new object[reader.FieldCount];
                reader.GetValues(values);
                rows.Add(JsonSerializer.Serialize(values));
            }
        }

        return string.Join("\n", rows);
    }
}
