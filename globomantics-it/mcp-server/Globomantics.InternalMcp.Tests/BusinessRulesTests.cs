using Microsoft.Data.Sqlite;

namespace Globomantics.InternalMcp.Tests;

public class BusinessRulesTests
{
    private static readonly string Rules = File.ReadAllText(Fixtures.Path("business-rules.md"));

    [Fact]
    public void RulesNameNoMultiwordTablesOrColumns()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using (var create = connection.CreateCommand())
        {
            create.CommandText = File.ReadAllText(Fixtures.Path("operations-schema.sql"));
            create.ExecuteNonQuery();
        }

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT name FROM (
                SELECT t.name FROM sqlite_schema AS t WHERE t.type = 'table'
                UNION SELECT c.name FROM sqlite_schema AS t, pragma_table_info(t.name) AS c
                WHERE t.type = 'table')
            WHERE name LIKE '%\_%' ESCAPE '\'
            """;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            Assert.DoesNotContain(reader.GetString(0), Rules);
        }
    }

    [Fact]
    public void RulesReferToNoSpecificShipment()
    {
        Assert.DoesNotMatch(@"(?i)\bGBL-\d{6}\b", Rules);
    }
}
