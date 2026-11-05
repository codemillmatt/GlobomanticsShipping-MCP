using GlobomanticsShipping.Shipments;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Tests.Shipments;

public class OperationsFixtureTests
{
    [Fact]
    public void FixtureIsConsistentAndRefersOnlyToExistingGblShipments()
    {
        using var connection = OpenFixture();
        using var integrity = connection.CreateCommand();
        integrity.CommandText = "PRAGMA integrity_check";
        Assert.Equal("ok", integrity.ExecuteScalar());

        using var foreignKeys = connection.CreateCommand();
        foreignKeys.CommandText = "PRAGMA foreign_key_check";
        using (var reader = foreignKeys.ExecuteReader())
        {
            Assert.False(reader.Read());
        }

        var store = new ShipmentStore(TimeProvider.System);
        using var references = connection.CreateCommand();
        references.CommandText = "SELECT DISTINCT shipment_reference FROM delivery_exceptions";
        using var rows = references.ExecuteReader();
        while (rows.Read())
        {
            var reference = rows.GetString(0);
            Assert.StartsWith("GBL-", reference);
            Assert.NotNull(store.Find(reference));
        }
    }

    [Theory]
    [InlineData("GBL-104203", 1)]
    [InlineData("GBL-104204", 1)]
    [InlineData("GBL-104211", 2)]
    [InlineData("GBL-104210", 0)]
    [InlineData("GBL-104201", 0)]
    [InlineData("GBL-104214", 0)]
    public void FixtureContainsTheRequiredUnresolvedCases(string reference, long expected)
    {
        using var connection = OpenFixture();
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
        using var connection = OpenFixture();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM delivery_exceptions AS e
            LEFT JOIN exception_playbooks AS p ON p.exception_code = e.exception_code
            WHERE p.exception_code IS NULL OR length(trim(p.recommended_action)) = 0
            """;

        Assert.Equal(0L, command.ExecuteScalar());
    }

    [Fact]
    public void ReadOnlyConnectionRejectsWrites()
    {
        using var connection = OpenFixture();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM delivery_exceptions WHERE exception_id = -1";

        var exception = Assert.Throws<SqliteException>(() => command.ExecuteNonQuery());
        Assert.Equal(8, exception.SqliteErrorCode);
    }

    private static SqliteConnection OpenFixture()
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(AppContext.BaseDirectory, "Data", "globomantics-operations.db"),
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false,
        }.ToString());
        connection.Open();
        return connection;
    }
}
