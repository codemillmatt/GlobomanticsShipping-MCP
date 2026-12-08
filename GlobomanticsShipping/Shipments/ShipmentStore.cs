using GlobomanticsShipping.Data;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Shipments;

/// <summary>
/// Reads and books shipments in the operations database.
/// </summary>
public sealed class ShipmentStore(ShippingDatabase database, TimeProvider time)
{
    private const string ReferencePrefix = "GBL-";
    private const int FirstReferenceNumber = 104201;

    private const string ShipmentColumns = """
        shipment_reference, provider_id, service_code,
        recipient_name, recipient_street, recipient_postal_code, recipient_city,
        weight_grams, booked_at_utc
        """;

    private readonly Lock _bookingLock = new();

    public IReadOnlyList<Shipment> All()
    {
        using var connection = database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {ShipmentColumns} FROM shipments ORDER BY shipment_reference";

        var shipments = new List<Shipment>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                shipments.Add(ReadShipment(reader));
            }
        }

        LoadEvents(connection, shipments);
        return shipments;
    }

    public Shipment? Find(string reference)
    {
        using var connection = database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {ShipmentColumns} FROM shipments WHERE shipment_reference = $reference";
        command.Parameters.AddWithValue("$reference", reference);

        Shipment shipment;
        using (var reader = command.ExecuteReader())
        {
            if (!reader.Read())
            {
                return null;
            }

            shipment = ReadShipment(reader);
        }

        LoadEvents(connection, [shipment]);
        return shipment;
    }

    public Shipment Book(string providerId, string serviceCode, Recipient recipient, decimal weightKg)
    {
        lock (_bookingLock)
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction(deferred: false);

            using var next = connection.CreateCommand();
            next.Transaction = transaction;
            next.CommandText = "SELECT MAX(CAST(substr(shipment_reference, 5) AS INTEGER)) FROM shipments";
            var highest = next.ExecuteScalar();
            var number = highest is long value ? (int)value + 1 : FirstReferenceNumber;

            var shipment = new Shipment
            {
                Reference = $"{ReferencePrefix}{number}",
                ProviderId = providerId,
                ServiceCode = serviceCode,
                Recipient = recipient,
                WeightKg = weightKg,
                BookedAt = time.GetUtcNow(),
            };

            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = $"""
                INSERT INTO shipments ({ShipmentColumns})
                VALUES ($reference, $provider, $service, $name, $street, $postalCode, $city, $weightGrams, $bookedAt)
                """;
            insert.Parameters.AddWithValue("$reference", shipment.Reference);
            insert.Parameters.AddWithValue("$provider", providerId);
            insert.Parameters.AddWithValue("$service", serviceCode);
            insert.Parameters.AddWithValue("$name", recipient.Name);
            insert.Parameters.AddWithValue("$street", recipient.Street);
            insert.Parameters.AddWithValue("$postalCode", recipient.PostalCode);
            insert.Parameters.AddWithValue("$city", recipient.City);
            insert.Parameters.AddWithValue("$weightGrams", (long)Math.Round(weightKg * 1000m, MidpointRounding.AwayFromZero));
            insert.Parameters.AddWithValue("$bookedAt", ShippingDatabase.FormatTimestamp(shipment.BookedAt));
            insert.ExecuteNonQuery();

            transaction.Commit();
            return shipment;
        }
    }

    private static Shipment ReadShipment(SqliteDataReader reader) => new()
    {
        Reference = reader.GetString(0),
        ProviderId = reader.GetString(1),
        ServiceCode = reader.GetString(2),
        Recipient = new Recipient(reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetString(6)),
        WeightKg = reader.GetInt64(7) / 1000m,
        BookedAt = ShippingDatabase.ParseTimestamp(reader.GetString(8)),
    };

    private static void LoadEvents(SqliteConnection connection, IReadOnlyList<Shipment> shipments)
    {
        if (shipments.Count == 0)
        {
            return;
        }

        var byReference = shipments.ToDictionary(s => s.Reference, StringComparer.OrdinalIgnoreCase);

        using var command = connection.CreateCommand();
        command.CommandText = shipments.Count == 1
            ? "SELECT shipment_reference, occurred_at_utc, status_code, location FROM tracking_events WHERE shipment_reference = $reference ORDER BY occurred_at_utc, event_id"
            : "SELECT shipment_reference, occurred_at_utc, status_code, location FROM tracking_events ORDER BY occurred_at_utc, event_id";
        if (shipments.Count == 1)
        {
            command.Parameters.AddWithValue("$reference", shipments[0].Reference);
        }

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (byReference.TryGetValue(reader.GetString(0), out var shipment))
            {
                shipment.Events.Add(new TrackingEvent(
                    ShippingDatabase.ParseTimestamp(reader.GetString(1)),
                    reader.GetString(2),
                    reader.GetString(3)));
            }
        }
    }
}
