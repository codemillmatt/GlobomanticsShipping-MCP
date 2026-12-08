using GlobomanticsShipping.Data;

namespace GlobomanticsShipping.Shipments;

public sealed class DeliveryExceptionStore(ShippingDatabase database)
{
    public IReadOnlyList<DeliveryException> UnresolvedFor(string reference)
    {
        using var connection = database.OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT e.exception_id, p.problem_label, e.details, p.recommended_action,
                   p.priority, e.reported_at_utc
            FROM delivery_exceptions AS e
            LEFT JOIN exception_playbooks AS p ON p.exception_code = e.exception_code
            WHERE e.shipment_reference = $reference AND e.resolved_at_utc IS NULL
            ORDER BY p.priority, e.reported_at_utc DESC, e.exception_id DESC
            """;
        command.Parameters.AddWithValue("$reference", reference.ToUpperInvariant());

        var problems = new List<DeliveryException>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (reader.IsDBNull(1) || reader.IsDBNull(3) || reader.IsDBNull(4)
                || string.IsNullOrWhiteSpace(reader.GetString(1))
                || string.IsNullOrWhiteSpace(reader.GetString(3))
                || reader.GetInt32(4) is < 1 or > 3)
            {
                throw new InvalidDataException($"Delivery problem {reader.GetInt64(0)} has an incomplete playbook.");
            }

            problems.Add(new DeliveryException(
                reader.GetInt64(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                ShippingDatabase.ParseTimestamp(reader.GetString(5))));
        }

        return problems;
    }
}
