using System.Globalization;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Data;

/// <summary>
/// The operations database. Creates the file from the embedded schema and seed scripts when it does not exist.
/// </summary>
public sealed class ShippingDatabase
{
    private const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

    public ShippingDatabase(string path)
    {
        FilePath = path;
        ConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWrite,
            ForeignKeys = true,
        }.ToString();
    }

    public string FilePath { get; }

    public string ConnectionString { get; }

    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public void EnsureCreated(TimeProvider time)
    {
        if (File.Exists(FilePath))
        {
            return;
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(FilePath))!;
        Directory.CreateDirectory(directory);
        var pending = Path.Combine(directory, $".{Path.GetFileName(FilePath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = pending,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true,
                Pooling = false,
            }.ToString()))
            {
                connection.Open();
                using var transaction = connection.BeginTransaction();
                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = ReadScript("schema.sql") + "\n" + ReadScript("seed.sql");
                command.Parameters.AddWithValue("$now", FormatTimestamp(time.GetUtcNow()));
                command.ExecuteNonQuery();
                transaction.Commit();
            }

            File.Move(pending, FilePath, overwrite: false);
        }
        finally
        {
            File.Delete(pending);
        }
    }

    public static string FormatTimestamp(DateTimeOffset value) =>
        value.ToUniversalTime().ToString(TimestampFormat, CultureInfo.InvariantCulture);

    public static DateTimeOffset ParseTimestamp(string value) =>
        DateTimeOffset.ParseExact(value, TimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);

    private static string ReadScript(string name)
    {
        using var stream = typeof(ShippingDatabase).Assembly.GetManifestResourceStream($"GlobomanticsShipping.Data.{name}")
            ?? throw new InvalidOperationException($"The embedded script '{name}' is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
