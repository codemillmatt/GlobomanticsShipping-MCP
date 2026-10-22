using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Providers.HarborPost;
using GlobomanticsShipping.Providers.HavsgrenLines;
using GlobomanticsShipping.Providers.Swiftline;
using GlobomanticsShipping.Shipments;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddSingleton<IProviderAdapter, HarborPostAdapter>();
builder.Services.AddSingleton<IProviderAdapter, SwiftlineAdapter>();
builder.Services.AddSingleton<IProviderAdapter, HavsgrenLinesAdapter>();
builder.Services.AddSingleton<ProviderDirectory>();
builder.Services.AddSingleton<ShipmentStore>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRequestLocalization("en-GB");
app.UseRouting();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();

public partial class Program;
