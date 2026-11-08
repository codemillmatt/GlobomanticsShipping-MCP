using GlobomanticsShipping.Data;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddSingleton(_ =>
{
    var configuredPath = builder.Configuration["Operations:DatabasePath"]
        ?? throw new InvalidOperationException("Set Operations:DatabasePath in configuration.");
    var database = new ShippingDatabase(ShippingDatabase.ResolvePath(configuredPath, builder.Environment.ContentRootPath));
    database.Validate();
    return database;
});
builder.Services.AddSingleton<ProviderDirectory>();
builder.Services.AddSingleton<ShipmentStore>();
builder.Services.AddSingleton<DeliveryExceptionStore>();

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
