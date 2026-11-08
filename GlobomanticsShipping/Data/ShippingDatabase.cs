using System.Globalization;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Data;

/// <summary>
/// Opens the externally supplied operations database.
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

    public SqliteConnection Open() => Open(ConnectionString);

    public SqliteConnection OpenReadOnly() => Open(new SqliteConnectionStringBuilder(ConnectionString)
    {
        Mode = SqliteOpenMode.ReadOnly,
    }.ToString());

    private static SqliteConnection Open(string connectionString)
    {
        var connection = new SqliteConnection(connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public static string ResolvePath(string path, string contentRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (path.StartsWith("~/", StringComparison.Ordinal) || path.StartsWith("~\\", StringComparison.Ordinal))
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (string.IsNullOrEmpty(home))
            {
                throw new InvalidOperationException("Cannot find the home folder for Operations:DatabasePath.");
            }

            path = Path.Combine(home, path[2..]);
        }

        return Path.GetFullPath(path, contentRoot);
    }

    public void Validate()
    {
        try
        {
            using (var stream = File.OpenRead(FilePath))
            {
                Span<byte> header = stackalloc byte[16];
                if (stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false) != header.Length
                    || !header.SequenceEqual("SQLite format 3\0"u8))
                {
                    throw new InvalidDataException("The file does not have a SQLite database header.");
                }
            }

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA user_version";
            var version = (long)command.ExecuteScalar()!;
            if (version != 1)
            {
                throw new InvalidDataException($"The database version is {version}. This app requires version 1.");
            }
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or SqliteException)
        {
            throw new InvalidOperationException(
                $"Cannot open the operations database at '{FilePath}': {ex.Message} Obtain the database files and set up a working copy as described in README.md. The app does not create the database.", ex);
        }
    }

    public static string FormatTimestamp(DateTimeOffset value) =>
        value.ToUniversalTime().ToString(TimestampFormat, CultureInfo.InvariantCulture);

    public static DateTimeOffset ParseTimestamp(string value) =>
        DateTimeOffset.ParseExact(value, TimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);

}
