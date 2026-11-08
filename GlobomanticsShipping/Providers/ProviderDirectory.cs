using GlobomanticsShipping.Data;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers;

/// <summary>
/// Loads providers from the operations database and uses them to describe shipments in Globomantics Shipping's terms.
/// </summary>
public sealed class ProviderDirectory
{
    private static readonly IReadOnlyDictionary<string, string> SupportedProviders =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["harbor-post"] = "Harbor Post",
            ["greyvall-couriers"] = "Greyvall Couriers",
            ["havsgren-lines"] = "Havsgren Lines",
        };

    private readonly IReadOnlyList<Provider> _providers;

    public ProviderDirectory(ShippingDatabase database)
    {
        _providers = Load(database);
    }

    public IReadOnlyList<Provider> All => _providers;

    public Provider? Find(string providerId) =>
        _providers.FirstOrDefault(p =>
            string.Equals(p.ProviderId, providerId, StringComparison.OrdinalIgnoreCase));

    public ShipmentOverview Describe(Shipment shipment)
    {
        var provider = Find(shipment.ProviderId)
            ?? throw new InvalidOperationException($"No provider is registered with id '{shipment.ProviderId}'.");

        var status = shipment.LatestEvent is { } latest
            ? provider.ToShipmentStatus(latest.StatusCode)
            : ShipmentStatus.Booked;

        return new ShipmentOverview(shipment, provider, provider.FindService(shipment.ServiceCode), status);
    }

    private static List<Provider> Load(ShippingDatabase database)
    {
        using var connection = database.Open();

        var services = new Dictionary<string, List<ServiceOption>>(StringComparer.OrdinalIgnoreCase);
        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT provider_id, service_code, service_name, service_level, transit_days
                FROM provider_services
                ORDER BY provider_id, sort_order
                """;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var list = services.TryGetValue(reader.GetString(0), out var existing)
                    ? existing
                    : services[reader.GetString(0)] = [];
                list.Add(new ServiceOption(
                    reader.GetString(1),
                    reader.GetString(2),
                    Enum.Parse<ServiceLevel>(reader.GetString(3)),
                    reader.GetInt32(4)));
            }
        }

        var mappings = new Dictionary<string, Dictionary<string, ShipmentStatus>>(StringComparer.OrdinalIgnoreCase);
        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT provider_id, status_code, shipment_status
                FROM provider_status_mappings
                ORDER BY provider_id, status_code
                """;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var map = mappings.TryGetValue(reader.GetString(0), out var existing)
                    ? existing
                    : mappings[reader.GetString(0)] = new(StringComparer.OrdinalIgnoreCase);
                map[reader.GetString(1)] = Enum.Parse<ShipmentStatus>(reader.GetString(2));
            }
        }

        var providers = new List<Provider>();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT provider_id, display_name FROM providers ORDER BY display_name";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetString(0);
                if (!SupportedProviders.TryGetValue(id, out var displayName))
                {
                    continue;
                }

                providers.Add(new Provider(
                    id,
                    displayName,
                    services.GetValueOrDefault(id) ?? [],
                    mappings.GetValueOrDefault(id) ?? new Dictionary<string, ShipmentStatus>(StringComparer.OrdinalIgnoreCase)));
            }
        }

        return providers;
    }
}

/// <summary>A shipment together with what its provider's codes mean.</summary>
public sealed record ShipmentOverview(
    Shipment Shipment,
    Provider Provider,
    ServiceOption? Service,
    ShipmentStatus Status);
