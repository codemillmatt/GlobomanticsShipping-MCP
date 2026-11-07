using GlobomanticsShipping.Data;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Tests.Support;

/// <summary>
/// A fresh operations database in a temporary folder, seeded at a fixed time.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    public static readonly DateTimeOffset Now = new(2026, 10, 9, 12, 0, 0, TimeSpan.Zero);

    private static readonly Lazy<TestDatabase> SharedDatabase = new(() =>
    {
        var database = new TestDatabase();
        AppDomain.CurrentDomain.ProcessExit += (_, _) => database.Dispose();
        return database;
    });
    private readonly string _folder;

    public TestDatabase()
    {
        _folder = Path.Combine(Path.GetTempPath(), $"globomantics-tests-{Guid.NewGuid():N}");
        Database = new ShippingDatabase(Path.Combine(_folder, "globomantics-operations.db"));
        Database.EnsureCreated(Time);
    }

    /// <summary>A read-only shared database for tests that do not write.</summary>
    public static TestDatabase Shared => SharedDatabase.Value;

    public FixedTimeProvider Time { get; } = new(Now);

    public ShippingDatabase Database { get; }

    public ShipmentStore CreateStore() => new(Database, Time);

    public ProviderDirectory CreateProviders() => new(Database);

    public Provider Provider(string providerId) => CreateProviders().Find(providerId)!;

    public SqliteConnection OpenReadOnly()
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Database.FilePath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false,
        }.ToString());
        connection.Open();
        return connection;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }
}

public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
