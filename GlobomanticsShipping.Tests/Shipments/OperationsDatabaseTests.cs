using GlobomanticsShipping.Tests.Support;
using GlobomanticsShipping.Data;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Tests.Shipments;

public class OperationsDatabaseTests : IDisposable
{
    private readonly TestDatabase Database = new();

    public void Dispose() => Database.Dispose();

    [Fact]
    public void NewDatabaseIsConsistent()
    {
        using var connection = Database.OpenReadOnly();
        using var integrity = connection.CreateCommand();
        integrity.CommandText = "PRAGMA integrity_check";
        Assert.Equal("ok", integrity.ExecuteScalar());

        using var foreignKeys = connection.CreateCommand();
        foreignKeys.CommandText = "PRAGMA foreign_key_check";
        using var reader = foreignKeys.ExecuteReader();
        Assert.False(reader.Read());
    }

    [Fact]
    public void EveryShipmentReferenceUsesTheGblPrefix()
    {
        using var connection = Database.OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT shipment_reference FROM shipments
            UNION SELECT shipment_reference FROM tracking_events
            UNION SELECT shipment_reference FROM delivery_exceptions
            """;
        using var rows = command.ExecuteReader();
        while (rows.Read())
        {
            Assert.StartsWith("GBL-", rows.GetString(0));
        }
    }

    [Theory]
    [InlineData("GBL-104203", 1)]
    [InlineData("GBL-104204", 1)]
    [InlineData("GBL-104211", 2)]
    [InlineData("GBL-104210", 0)]
    [InlineData("GBL-104201", 0)]
    [InlineData("GBL-104214", 0)]
    public void SeedContainsTheExpectedUnresolvedProblems(string reference, long expected)
    {
        using var connection = Database.OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM delivery_exceptions
            WHERE shipment_reference = $reference AND resolved_at_utc IS NULL
            """;
        command.Parameters.AddWithValue("$reference", reference);

        Assert.Equal(expected, command.ExecuteScalar());
    }

    [Fact]
    public void EveryProblemHasANonemptyPlaybookAction()
    {
        using var connection = Database.OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM delivery_exceptions AS e
            LEFT JOIN exception_playbooks AS p ON p.exception_code = e.exception_code
            WHERE p.exception_code IS NULL OR length(trim(p.recommended_action)) = 0
            """;

        Assert.Equal(0L, command.ExecuteScalar());
    }

    [Fact]
    public void SeedTimesAreRelativeToCreation()
    {
        using var connection = Database.OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT MAX(booked_at_utc) FROM shipments";

        Assert.Equal(ShippingDatabase.FormatTimestamp(Database.Time.GetUtcNow().AddHours(-2)), command.ExecuteScalar());
    }

    [Fact]
    public void ReadOnlyConnectionRejectsWrites()
    {
        using var connection = Database.OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM delivery_exceptions WHERE exception_id = -1";

        var exception = Assert.Throws<SqliteException>(() => command.ExecuteNonQuery());
        Assert.Equal(8, exception.SqliteErrorCode);
    }

    [Fact]
    public void ExistingDatabaseIsNotRecreated()
    {
        using var database = new TestDatabase();
        var booked = database.CreateStore().Book("harbor-post", "HP-ECO", new("Ava Hall", "Example Street 103", "000 00", "Stockholm"), 1m);

        database.Database.Validate();

        Assert.NotNull(database.CreateStore().Find(booked.Reference));
    }

    [Fact]
    public void SeparateCopiesDoNotShareBookings()
    {
        using var other = new TestDatabase();
        var booked = Database.CreateStore().Book("harbor-post", "HP-ECO", new("Ava Hall", "Example Street 103", "000 00", "Stockholm"), 1m);

        Assert.NotNull(Database.CreateStore().Find(booked.Reference));
        Assert.Null(other.CreateStore().Find(booked.Reference));
        Assert.Equal(Database.Time.GetUtcNow(), other.Time.GetUtcNow());
    }

    [Fact]
    public void HomePathIsResolvedAgainstUserProfile()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".globomantics-shipping", "globomantics-operations.db");
        Assert.Equal(expected, ShippingDatabase.ResolvePath("~/.globomantics-shipping/globomantics-operations.db", Path.GetTempPath()));
    }

    [Fact]
    public void RelativePathIsResolvedAgainstContentRoot()
    {
        var root = Path.GetTempPath();
        Assert.Equal(Path.GetFullPath("data/operations.db", root), ShippingDatabase.ResolvePath("data/operations.db", root));
    }

    [Fact]
    public void AbsolutePathIsPreserved()
    {
        var path = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "operations.db"));
        Assert.Equal(path, ShippingDatabase.ResolvePath(path, Path.GetTempPath()));
    }
}
