using Microsoft.Data.Sqlite;

namespace Globomantics.InternalMcp.Tests;

public class SchemaDescriptionTests
{
    private static readonly string Description = File.ReadAllText(Fixtures.Path("database-schema.md"));
    private static readonly string Schema = File.ReadAllText(Fixtures.Path("operations-schema.sql"));

    [Fact]
    public void DescriptionContainsEveryDefinitionFromTheSchema()
    {
        foreach (var definition in Query("SELECT sql FROM sqlite_schema WHERE sql IS NOT NULL"))
        {
            Assert.Contains(definition + ";", Description);
        }
    }

    [Fact]
    public void DescriptionNamesEveryTableColumnAndIndex()
    {
        foreach (var table in Query("SELECT name FROM sqlite_schema WHERE type = 'table'"))
        {
            Assert.Contains($"## Table: {table}", Description);
            foreach (var column in Query($"SELECT name FROM pragma_table_info('{table}')"))
            {
                Assert.Contains($"| `{column}` |", Description);
            }
        }

        foreach (var index in Query("SELECT name FROM sqlite_schema WHERE type = 'index' AND sql IS NOT NULL"))
        {
            Assert.Contains($"| `{index}` |", Description);
        }
    }

    [Fact]
    public void DescriptionContainsNoDataRows()
    {
        Assert.DoesNotContain("INSERT", Description, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotMatch(@"GBL-\d{6}", Description);
    }

    [Fact]
    public void PreparedDatabaseMatchesTheAuthoritativeSchema()
    {
        using var expected = new SqliteConnection("Data Source=:memory:");
        expected.Open();
        using var create = expected.CreateCommand();
        create.CommandText = Schema;
        create.ExecuteNonQuery();

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Fixtures.Path("globomantics-operations-template.db"),
            Mode = SqliteOpenMode.ReadOnly
        }.ToString();
        using var actual = new SqliteConnection(connectionString);
        actual.Open();

        const string definitions = """
            SELECT type || ':' || name || ':' || tbl_name || ':' || sql
            FROM sqlite_schema
            WHERE sql IS NOT NULL
            ORDER BY type, name
            """;
        Assert.Equal(Query(expected, definitions), Query(actual, definitions));
        Assert.Equal(
            Query(expected, "SELECT CAST(user_version AS TEXT) FROM pragma_user_version"),
            Query(actual, "SELECT CAST(user_version AS TEXT) FROM pragma_user_version"));
    }

    private static List<string> Query(string sql)
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using (var create = connection.CreateCommand())
        {
            create.CommandText = Schema;
            create.ExecuteNonQuery();
        }

        return Query(connection, sql);
    }

    private static List<string> Query(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        var values = new List<string>();
        while (reader.Read())
        {
            values.Add(reader.GetString(0));
        }

        return values;
    }
}

internal static class Fixtures
{
    public static string Path(string name) => System.IO.Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
}
