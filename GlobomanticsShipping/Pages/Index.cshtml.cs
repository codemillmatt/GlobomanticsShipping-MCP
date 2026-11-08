using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Pages;

public class IndexModel(ShipmentStore store, ProviderDirectory providers, TimeProvider time) : PageModel
{
    public static IReadOnlyList<(string Key, string Label)> Views { get; } =
    [
        ("all", "All"),
        ("in-progress", "In progress"),
        ("attention", "Needs attention"),
        ("delivered", "Delivered"),
    ];

    [BindProperty(SupportsGet = true)]
    public string Show { get; set; } = "all";

    [BindProperty(SupportsGet = true)]
    public string? Provider { get; set; }

    public IReadOnlyList<Provider> Providers => providers.All;
    public IReadOnlyList<ShipmentOverview> Shipments { get; private set; } = [];
    public Dictionary<string, int> Counts { get; } = [];
    public DateTimeOffset Now { get; private set; }

    public void OnGet()
    {
        Now = time.GetUtcNow();

        var forProvider = store.All()
            .Where(s => providers.Find(s.ProviderId) is not null)
            .Where(s => string.IsNullOrEmpty(Provider) || s.ProviderId == Provider)
            .Select(providers.Describe)
            .ToList();

        foreach (var (key, _) in Views)
        {
            Counts[key] = forProvider.Count(s => Matches(key, s.Status));
        }

        Shipments = forProvider
            .Where(s => Matches(Show, s.Status))
            .OrderByDescending(s => s.Shipment.LastActivity)
            .ToList();
    }

    private static bool Matches(string view, ShipmentStatus status) => view switch
    {
        "in-progress" => status is not ShipmentStatus.Delivered && !status.NeedsAttention(),
        "attention" => status.NeedsAttention(),
        "delivered" => status is ShipmentStatus.Delivered,
        _ => true,
    };
}
