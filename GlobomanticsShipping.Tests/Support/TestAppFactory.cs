using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GlobomanticsShipping.Tests.Support;

/// <summary>
/// Runs the app against its own temporary operations database.
/// </summary>
public sealed class TestAppFactory : WebApplicationFactory<Program>
{
    private readonly TestDatabase _database = new();
    private readonly string? _databasePath;

    public TestAppFactory(string? databasePath = null) => _databasePath = databasePath;

    public string DatabasePath => _databasePath ?? _database.Database.FilePath;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Operations:DatabasePath", DatabasePath);
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(_database.Time);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _database.Dispose();
    }
}
