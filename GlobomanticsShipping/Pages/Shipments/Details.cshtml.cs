using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Pages.Shipments;

public class DetailsModel(
    ShipmentStore store,
    ProviderDirectory providers,
    DeliveryExceptionStore exceptions,
    ILogger<DetailsModel> logger) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string Show { get; set; } = "all";

    [BindProperty(SupportsGet = true)]
    public string? Provider { get; set; }

    public ShipmentOverview Overview { get; private set; } = null!;

    public IReadOnlyList<(TrackingEvent Event, ShipmentStatus Status)> Timeline { get; private set; } = [];

    public IReadOnlyList<DeliveryException> DeliveryExceptions { get; private set; } = [];

    public bool DeliveryExceptionsAvailable { get; private set; }

    [TempData]
    public string? Notice { get; set; }

    public IActionResult OnGet(string reference)
    {
        if (store.Find(reference) is not { } shipment || providers.Find(shipment.ProviderId) is null)
        {
            return NotFound();
        }

        Overview = providers.Describe(shipment);
        Timeline = shipment.Events
            .OrderByDescending(e => e.OccurredAt)
            .Select(e => (e, Overview.Provider.ToShipmentStatus(e.StatusCode)))
            .ToList();

        try
        {
            DeliveryExceptions = exceptions.UnresolvedFor(shipment.Reference);
            DeliveryExceptionsAvailable = true;
        }
        catch (Exception ex) when (ex is SqliteException or InvalidDataException or FormatException)
        {
            logger.LogError(ex, "Delivery problem information is not available for shipment {Reference}.", shipment.Reference);
        }

        return Page();
    }
}
