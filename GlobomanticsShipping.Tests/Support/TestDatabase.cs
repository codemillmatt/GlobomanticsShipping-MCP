using System.Security.Cryptography;
using System.Text.Json;
using GlobomanticsShipping.Data;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Tests.Support;

/// <summary>A private copy of the externally supplied test database.</summary>
public sealed class TestDatabase : IDisposable
{
    private readonly string _folder;

    public TestDatabase()
    {
        var template = Environment.GetEnvironmentVariable("GLOBOMANTICS_TEST_DATABASE")
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".globomantics-shipping", "globomantics-operations-template.db");
        if (!Path.IsPathFullyQualified(template))
        {
            throw new InvalidOperationException("GLOBOMANTICS_TEST_DATABASE must be an absolute path.");
        }

        var metadataPath = Path.ChangeExtension(template, ".json");
        if (!File.Exists(template) || !File.Exists(metadataPath))
        {
            throw new InvalidOperationException(
                $"The test database template or its metadata is missing: '{template}' and '{metadataPath}'. See README.md for setup.");
        }

        TemplateMetadata metadata;
        try
        {
            metadata = JsonSerializer.Deserialize<TemplateMetadata>(File.ReadAllText(metadataPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidDataException("Metadata is empty.");
            if (metadata.FormatVersion != 1 || string.IsNullOrEmpty(metadata.SeededAtUtc) || string.IsNullOrEmpty(metadata.Sha256))
            {
                throw new InvalidDataException("Metadata must include formatVersion 1, seededAtUtc and sha256.");
            }

            Time = new FixedTimeProvider(ShippingDatabase.ParseTimestamp(metadata.SeededAtUtc));
            using var stream = File.OpenRead(template);
            var actualHash = Convert.ToHexString(SHA256.HashData(stream));
            if (!string.Equals(actualHash, metadata.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("The template SHA-256 does not match its metadata.");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or FormatException or InvalidDataException)
        {
            throw new InvalidOperationException($"Cannot use test database template '{template}' and metadata '{metadataPath}'. See README.md for setup.", ex);
        }

        _folder = Path.Combine(Path.GetTempPath(), $"globomantics-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_folder);
        try
        {
            var path = Path.Combine(_folder, "globomantics-operations.db");
            File.Copy(template, path);
            Database = new ShippingDatabase(path);
            Database.Validate();
        }
        catch
        {
            Directory.Delete(_folder, recursive: true);
            throw;
        }
    }

    public FixedTimeProvider Time { get; }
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

    private sealed record TemplateMetadata(int FormatVersion, string? SeededAtUtc, string? Sha256);
}

public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
