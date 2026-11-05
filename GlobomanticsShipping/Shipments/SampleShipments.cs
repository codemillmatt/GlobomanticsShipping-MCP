namespace GlobomanticsShipping.Shipments;

/// <summary>
/// The shipments Globomantics Shipping starts with. Times are relative to startup so the data always looks current.
/// The Havsgren Lines shipments were booked during the pilot.
/// </summary>
internal static class SampleShipments
{
    public static List<Shipment> Create(DateTimeOffset now) =>
    [
        Build(now, "GBL-104201", "harbor-post", "HP-ECO", new("John Doe", "Example Street 1", "000 00", "Linköping"), 2.4m,
            (98, "PRE_ADVICE", "Gothenburg"),
            (90, "ACCEPTED", "Gothenburg terminal"),
            (70, "IN_TRANSIT", "Jönköping depot"),
            (30, "ARRIVED_AT_DEPOT", "Linköping depot"),
            (8, "OUT_FOR_DELIVERY", "Linköping"),
            (4, "DELIVERED", "Linköping")),

        Build(now, "GBL-104202", "harbor-post", "HP-PRI", new("Jane Smith", "Example Street 2", "000 00", "Uppsala"), 1.1m,
            (50, "PRE_ADVICE", "Gothenburg"),
            (44, "ACCEPTED", "Gothenburg terminal"),
            (20, "IN_TRANSIT", "Örebro depot")),

        Build(now, "GBL-104203", "harbor-post", "HP-ECO", new("Michael Johnson", "Example Street 3", "000 00", "Malmö"), 5.6m,
            (120, "PRE_ADVICE", "Gothenburg"),
            (110, "ACCEPTED", "Gothenburg terminal"),
            (96, "IN_TRANSIT", "Halmstad depot"),
            (50, "ARRIVED_AT_DEPOT", "Malmö depot"),
            (27, "OUT_FOR_DELIVERY", "Malmö"),
            (22, "NOT_DELIVERED", "Malmö")),

        Build(now, "GBL-104204", "harbor-post", "HP-PRI", new("Emily Williams", "Example Street 4", "000 00", "Sundsvall"), 3.0m,
            (75, "PRE_ADVICE", "Gothenburg"),
            (70, "ACCEPTED", "Gothenburg terminal"),
            (52, "IN_TRANSIT", "Gävle depot"),
            (40, "HELD", "Sundsvall depot")),

        Build(now, "GBL-104205", "swiftline", "GC-2H", new("James Brown", "Example Street 5", "000 00", "Gothenburg"), 1.2m,
            (3, "CRT", "Gothenburg"),
            (2.6, "PKU", "Gothenburg warehouse"),
            (2.2, "ENR", "Gothenburg"),
            (1.6, "OFD", "Gothenburg"),
            (1.1, "DLV", "Gothenburg")),

        Build(now, "GBL-104206", "swiftline", "GC-SD", new("Emma Taylor", "Example Street 6", "000 00", "Gothenburg"), 4.2m,
            (6, "CRT", "Gothenburg"),
            (5, "PKU", "Gothenburg warehouse"),
            (4.5, "ENR", "Gothenburg"),
            (0.5, "OFD", "Gothenburg")),

        Build(now, "GBL-104207", "swiftline", "GC-SD", new("William Clark", "Example Street 7", "000 00", "Gothenburg"), 0.9m,
            (30, "CRT", "Gothenburg"),
            (29, "PKU", "Gothenburg warehouse"),
            (27, "OFD", "Gothenburg"),
            (26, "ATT", "Gothenburg"),
            (6, "RTS", "Gothenburg warehouse")),

        Build(now, "GBL-104208", "havsgren-lines", "HL-STD", new("Olivia Miller", "Example Street 8", "000 00", "Stockholm"), 1.8m,
            (52, "MANIFESTED", "Gothenburg"),
            (47, "COLLECTED", "Gothenburg warehouse"),
            (40, "AT_HUB", "Havsgren Lines terminal Jönköping"),
            (30, "IN_LINEHAUL", "Jönköping to Stockholm"),
            (14, "AT_HUB", "Havsgren Lines terminal Stockholm"),
            (3, "WITH_COURIER", "Stockholm")),

        Build(now, "GBL-104209", "havsgren-lines", "HL-NXT", new("Liam Anderson", "Example Street 9", "000 00", "Stockholm"), 0.7m,
            (30, "MANIFESTED", "Gothenburg"),
            (26, "COLLECTED", "Gothenburg warehouse"),
            (20, "AT_HUB", "Havsgren Lines terminal Stockholm"),
            (8, "WITH_COURIER", "Stockholm"),
            (6, "DELIVERED_NEIGHBOUR", "Stockholm")),

        Build(now, "GBL-104210", "havsgren-lines", "HL-ECO", new("Sophia Lewis", "Example Street 10", "000 00", "Uppsala"), 6.5m,
            (70, "MANIFESTED", "Gothenburg"),
            (66, "COLLECTED", "Gothenburg warehouse"),
            (60, "AT_HUB", "Havsgren Lines terminal Jönköping"),
            (26, "WITH_COURIER", "Uppsala"),
            (24, "ATTEMPT_FAILED", "Uppsala"),
            (4, "IN_LOCKER", "Uppsala Central parcel locker")),

        Build(now, "GBL-104211", "havsgren-lines", "HL-STD", new("Benjamin Thomas", "Example Street 11", "000 00", "Malmö"), 2.2m,
            (20, "MANIFESTED", "Gothenburg"),
            (15, "COLLECTED", "Gothenburg warehouse"),
            (5, "ADDRESS_QUERY", "Havsgren Lines terminal Malmö")),

        Build(now, "GBL-104212", "harbor-post", "HP-ECO", new("Lucas Martin", "Example Street 12", "000 00", "Uppsala"), 1.4m, 2),

        Build(now, "GBL-104213", "harbor-post", "HP-PRI", new("Grace Lee", "Example Street 13", "000 00", "Malmö"), 2.1m, 4,
            (3, "PRE_ADVICE", "Gothenburg")),
    ];

    private static Shipment Build(
        DateTimeOffset now,
        string reference,
        string providerId,
        string serviceCode,
        Recipient recipient,
        decimal weightKg,
        params (double HoursAgo, string Code, string Location)[] events) =>
        Build(now, reference, providerId, serviceCode, recipient, weightKg,
            events.Length == 0 ? 0 : events[0].HoursAgo, events);

    private static Shipment Build(
        DateTimeOffset now,
        string reference,
        string providerId,
        string serviceCode,
        Recipient recipient,
        decimal weightKg,
        double bookedHoursAgo,
        params (double HoursAgo, string Code, string Location)[] events)
    {
        var shipment = new Shipment
        {
            Reference = reference,
            ProviderId = providerId,
            ServiceCode = serviceCode,
            Recipient = recipient,
            WeightKg = weightKg,
            BookedAt = now.AddHours(-bookedHoursAgo),
        };

        foreach (var (hoursAgo, code, location) in events)
        {
            shipment.Events.Add(new TrackingEvent(now.AddHours(-hoursAgo), code, location));
        }

        return shipment;
    }
}
