using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Pages.Shipments;

public class DetailsModel(ShipmentStore store, ProviderDirectory providers) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string Show { get; set; } = "all";

    [BindProperty(SupportsGet = true)]
    public string? Provider { get; set; }

    public ShipmentOverview Overview { get; private set; } = null!;

    public IReadOnlyList<(TrackingEvent Event, ShipmentStatus Status)> Timeline { get; private set; } = [];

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

        return Page();
    }
}
