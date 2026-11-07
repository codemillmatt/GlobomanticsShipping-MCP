using GlobomanticsShipping.Data;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddSingleton(services =>
{
    var configuredPath = builder.Configuration["Operations:DatabasePath"]
        ?? throw new InvalidOperationException("Set Operations:DatabasePath in configuration.");
    var database = new ShippingDatabase(Path.GetFullPath(configuredPath, builder.Environment.ContentRootPath));
    database.EnsureCreated(services.GetRequiredService<TimeProvider>());
    return database;
});
builder.Services.AddSingleton<ProviderDirectory>();
builder.Services.AddSingleton<ShipmentStore>();

var app = builder.Build();

app.Services.GetRequiredService<ShippingDatabase>();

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
