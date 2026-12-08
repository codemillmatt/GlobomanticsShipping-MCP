using GlobomanticsShipping.Data;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Tests.Shipments;

public sealed class DeliveryExceptionStoreTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly DeliveryExceptionStore _store;

    public DeliveryExceptionStoreTests()
    {
        DeliveryExceptionTestData.Seed(_database.Database, _database.Time.GetUtcNow());
        _store = new DeliveryExceptionStore(_database.Database);
    }

    public void Dispose() => _database.Dispose();

    [Theory]
    [InlineData("GBL-104201")]
    [InlineData("gbl-104201")]
    [Trait("BusinessRule", "EXC-2")]
    [Trait("BusinessRule", "EXC-6")]
    [Trait("BusinessRule", "REF-3")]
    public void ReturnsOnlySelectedShipmentsOpenProblemsByUrgencyThenRecency(string reference)
    {
        var problems = _store.UnresolvedFor(reference);

        Assert.Equal([900003L, 900001L, 900002L, 900004L], problems.Select(p => p.Id));
        Assert.Equal([1, 1, 2, 3], problems.Select(p => p.Priority));
        Assert.Equal(_database.Time.GetUtcNow().AddDays(-1), problems[0].ReportedAt);
        Assert.DoesNotContain(problems, p => p.Details is "Resolved report" or "Other shipment report");
    }

    [Fact]
    [Trait("BusinessRule", "EXC-3")]
    public void AgeAndDeliveredTrackingStatusDoNotResolveAProblem()
    {
        var shipment = _database.CreateStore().Find("GBL-104201")!;
        Assert.Equal(ShipmentStatus.Delivered, _database.CreateProviders().Describe(shipment).Status);

        Assert.Contains(_store.UnresolvedFor(shipment.Reference), p =>
            p.Details == "Old open report" && p.ReportedAt == _database.Time.GetUtcNow().AddDays(-20));
    }

    [Fact]
    [Trait("BusinessRule", "EXC-4")]
    [Trait("BusinessRule", "EXC-5")]
    public void ReturnsExactReportAndPlaybookTextWithoutTrimmingOrGeneratingActions()
    {
        const string title = "  Operations title & <text>  ";
        const string action = "  Playbook line one.\nPlaybook line two.  ";
        DeliveryExceptionTestData.Execute(_database.Database, """
            UPDATE exception_playbooks SET problem_label = $title, recommended_action = $action
            WHERE exception_code = 'TEST_URGENT'
            """, ("$title", title), ("$action", action));

        var problem = _store.UnresolvedFor("GBL-104201")[0];

        Assert.Equal(title, problem.Title);
        Assert.Equal("Newer urgent report", problem.Details);
        Assert.Equal(action, problem.RecommendedAction);
    }

    [Fact]
    [Trait("BusinessRule", "EXC-6")]
    public void IdenticalUrgencyAndReportTimesHaveDeterministicOrdering()
    {
        DeliveryExceptionTestData.Execute(_database.Database, """
            UPDATE delivery_exceptions SET reported_at_utc = (
                SELECT reported_at_utc FROM delivery_exceptions WHERE exception_id = 900003
            ) WHERE exception_id = 900001
            """);

        Assert.Equal([900003L, 900001L, 900002L, 900004L],
            _store.UnresolvedFor("GBL-104201").Select(p => p.Id));
    }

    [Fact]
    [Trait("BusinessRule", "EXC-7")]
    public void ResolvedOnlyAndUnaffectedShipmentsHaveNoOpenProblems()
    {
        DeliveryExceptionTestData.Execute(_database.Database, """
            UPDATE delivery_exceptions SET resolved_at_utc = $now WHERE shipment_reference = 'GBL-104201'
            """, ("$now", ShippingDatabase.FormatTimestamp(_database.Time.GetUtcNow())));

        Assert.Empty(_store.UnresolvedFor("GBL-104201"));
        Assert.Empty(_store.UnresolvedFor("GBL-104210"));
        Assert.Single(_store.UnresolvedFor("GBL-104211"));
    }

    [Fact]
    [Trait("BusinessRule", "EXC-8")]
    public void NewlyBookedShipmentHasNoProblems()
    {
        var shipment = _database.CreateStore().Book("harbor-post", "HP-ECO",
            new("Test recipient", "Test street", "000 00", "Test city"), 1m);

        Assert.Empty(_store.UnresolvedFor(shipment.Reference));
    }

    [Theory]
    [InlineData("ALTER TABLE delivery_exceptions RENAME TO unavailable_reports")]
    [InlineData("ALTER TABLE exception_playbooks RENAME TO unavailable_playbooks")]
    [Trait("BusinessRule", "EXC-9")]
    public void MissingExceptionDataThrowsInsteadOfReturningAnEmptyResult(string sql)
    {
        DeliveryExceptionTestData.Execute(_database.Database, sql);

        Assert.Throws<SqliteException>(() => _store.UnresolvedFor("GBL-104201"));
    }

    [Theory]
    [InlineData("PRAGMA foreign_keys = OFF; DELETE FROM exception_playbooks WHERE exception_code = 'TEST_URGENT'")]
    [InlineData("UPDATE exception_playbooks SET recommended_action = ' ' WHERE exception_code = 'TEST_URGENT'")]
    [Trait("BusinessRule", "EXC-5")]
    [Trait("BusinessRule", "EXC-9")]
    public void MissingOrIncompletePlaybookThrowsInsteadOfHidingReports(string sql)
    {
        DeliveryExceptionTestData.Execute(_database.Database, sql);

        Assert.Throws<InvalidDataException>(() => _store.UnresolvedFor("GBL-104201"));
    }

    [Fact]
    [Trait("BusinessRule", "EXC-9")]
    public void InvalidReportTimeIsNotTreatedAsNoProblems()
    {
        DeliveryExceptionTestData.Execute(_database.Database,
            "UPDATE delivery_exceptions SET reported_at_utc = 'invalid' WHERE exception_id = 900003");

        Assert.Throws<FormatException>(() => _store.UnresolvedFor("GBL-104201"));
    }

    [Fact]
    [Trait("BusinessRule", "EXC-10")]
    [Trait("BusinessRule", "EXC-11")]
    public void ReadingProblemsDoesNotChangeBookingsTrackingReportsOrPlaybooks()
    {
        var before = DeliveryExceptionTestData.Snapshot(_database.Database);

        _ = _store.UnresolvedFor("GBL-104201");
        _ = _store.UnresolvedFor("GBL-104211");

        Assert.Equal(before, DeliveryExceptionTestData.Snapshot(_database.Database));
    }

    [Fact]
    public void ShippingDatabaseReadOnlyConnectionRejectsWritesAndEnablesForeignKeys()
    {
        using var connection = _database.Database.OpenReadOnly();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys";
        Assert.Equal(1L, command.ExecuteScalar());
        command.CommandText = "DELETE FROM delivery_exceptions WHERE exception_id = -1";

        Assert.Equal(8, Assert.Throws<SqliteException>(() => command.ExecuteNonQuery()).SqliteErrorCode);
    }
}
