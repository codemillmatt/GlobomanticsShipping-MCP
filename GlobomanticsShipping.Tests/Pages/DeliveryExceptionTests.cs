using System.Net;
using System.Text.RegularExpressions;
using GlobomanticsShipping.Data;
using GlobomanticsShipping.Pages.Shipments;
using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GlobomanticsShipping.Tests.Pages;

public sealed class DeliveryExceptionTests : IDisposable
{
    private readonly TestAppFactory _factory = new();
    private readonly HttpClient _client;
    private readonly ShippingDatabase _database;
    private readonly TimeProvider _time;

    public DeliveryExceptionTests()
    {
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });
        _database = _factory.Services.GetRequiredService<ShippingDatabase>();
        _time = _factory.Services.GetRequiredService<TimeProvider>();
        DeliveryExceptionTestData.Seed(_database, _time.GetUtcNow());
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    [Trait("BusinessRule", "EXC-1")]
    [Trait("BusinessRule", "EXC-2")]
    [Trait("BusinessRule", "EXC-4")]
    [Trait("BusinessRule", "EXC-5")]
    [Trait("BusinessRule", "EXC-6")]
    [Trait("BusinessRule", "EXC-10")]
    public async Task PanelShowsOnlyOpenReportsWithPlaybookActionsInPriorityOrder()
    {
        var html = await _client.GetStringAsync("/shipments/gbl-104201");
        var panel = Panel(html);

        Assert.Contains("<h1>GBL-104201</h1>", html);
        Assert.Contains("Delivery exceptions", panel);
        Assert.Contains("Urgent test problem", panel);
        Assert.Contains("Normal test problem", panel);
        Assert.Contains("Low test problem", panel);
        Assert.Contains("Exact urgent playbook text.", panel);
        Assert.Contains("Exact normal playbook text.", panel);
        Assert.Contains("Exact low playbook text.", panel);
        Assert.Contains("Recommended next action:", panel);
        Assert.Equal(4, Regex.Matches(panel, "<li>").Count);
        var expected = new[] { "Newer urgent report", "Old open report", "Normal report", "Newest low priority report" };
        var positions = expected.Select(text => panel.IndexOf(text, StringComparison.Ordinal)).ToArray();
        Assert.All(positions, position => Assert.True(position >= 0));
        Assert.Equal(positions.Order(), positions);
        Assert.DoesNotContain("Resolved report", panel);
        Assert.DoesNotContain("Other shipment report", panel);
        Assert.DoesNotContain("No unresolved delivery problems.", panel);
        Assert.DoesNotContain("not available", panel);
        Assert.DoesNotContain("<form", panel);
        Assert.DoesNotContain("<button", panel);
        Assert.DoesNotContain("<a ", panel);
    }

    [Fact]
    [Trait("BusinessRule", "EXC-4")]
    [Trait("BusinessRule", "EXC-5")]
    public async Task PanelHtmlEncodesReportAndPlaybookText()
    {
        const string title = "<script>title</script>";
        const string details = "<img src=x onerror=alert(1)>";
        const string action = "<button onclick=alert(1)>action & text</button>";
        DeliveryExceptionTestData.Execute(_database, """
            UPDATE exception_playbooks SET problem_label = $title, recommended_action = $action
            WHERE exception_code = 'TEST_URGENT';
            UPDATE delivery_exceptions SET details = $details WHERE exception_id = 900003;
            """, ("$title", title), ("$details", details), ("$action", action));

        var panel = Panel(await _client.GetStringAsync("/shipments/GBL-104201"));

        foreach (var text in new[] { title, details, action })
        {
            Assert.Contains(WebUtility.HtmlEncode(text), panel);
            Assert.DoesNotContain(text, panel);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("BusinessRule", "EXC-7")]
    public async Task PanelShowsExactEmptyStateForNoOpenOrOnlyResolvedProblems(bool resolvedOnly)
    {
        if (resolvedOnly)
        {
            DeliveryExceptionTestData.Execute(_database, """
                UPDATE delivery_exceptions SET resolved_at_utc = $now WHERE shipment_reference = 'GBL-104201'
                """, ("$now", ShippingDatabase.FormatTimestamp(_time.GetUtcNow())));
        }

        var panel = Panel(await _client.GetStringAsync(
            resolvedOnly ? "/shipments/GBL-104201" : "/shipments/GBL-104210"));

        Assert.Contains("No unresolved delivery problems.", panel);
        Assert.DoesNotContain("<li>", panel);
        Assert.DoesNotContain("not available", panel);
    }

    [Theory]
    [InlineData("ALTER TABLE delivery_exceptions RENAME TO unavailable_reports")]
    [InlineData("ALTER TABLE exception_playbooks RENAME TO unavailable_playbooks")]
    [InlineData("PRAGMA foreign_keys = OFF; DELETE FROM exception_playbooks WHERE exception_code = 'TEST_URGENT'")]
    [InlineData("UPDATE exception_playbooks SET recommended_action = '' WHERE exception_code = 'TEST_URGENT'")]
    [InlineData("UPDATE delivery_exceptions SET reported_at_utc = 'invalid' WHERE exception_id = 900003")]
    [Trait("BusinessRule", "EXC-9")]
    [Trait("BusinessRule", "EXC-11")]
    public async Task UnavailableProblemInformationDoesNotHideShipmentOrChangeTracking(string sql)
    {
        var before = await _client.GetStringAsync("/shipments/GBL-104201?show=delivered&provider=harbor-post");
        DeliveryExceptionTestData.Execute(_database, sql);

        var after = await _client.GetStringAsync("/shipments/GBL-104201?show=delivered&provider=harbor-post");
        var panel = Panel(after);

        Assert.Contains("Delivery problem information is not available.", panel);
        Assert.DoesNotContain("No unresolved delivery problems.", panel);
        Assert.DoesNotContain("<li>", panel);
        Assert.Contains("<h1>GBL-104201</h1>", after);
        Assert.Equal(Section(before, "tracking"), Section(after, "tracking"));
        Assert.Equal(Regex.Match(before, """<article class="label".*?</article>""", RegexOptions.Singleline).Value,
            Regex.Match(after, """<article class="label".*?</article>""", RegexOptions.Singleline).Value);
        Assert.Equal(Regex.Match(before, """<a class="back".*?</a>""").Value,
            Regex.Match(after, """<a class="back".*?</a>""").Value);
    }

    [Fact]
    [Trait("BusinessRule", "EXC-9")]
    public void QueryFailureIsLoggedAndAvailabilityRemainsFalse()
    {
        DeliveryExceptionTestData.Execute(_database, "ALTER TABLE delivery_exceptions RENAME TO unavailable_reports");
        var logger = new RecordingLogger();
        var model = new DetailsModel(new ShipmentStore(_database, _time), new ProviderDirectory(_database),
            new DeliveryExceptionStore(_database), logger);

        Assert.IsType<PageResult>(model.OnGet("GBL-104201"));

        Assert.False(model.DeliveryExceptionsAvailable);
        Assert.Empty(model.DeliveryExceptions);
        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.IsType<SqliteException>(entry.Error);
        Assert.Contains("GBL-104201", entry.Message);
    }

    [Fact]
    [Trait("BusinessRule", "EXC-8")]
    [Trait("BusinessRule", "EXC-11")]
    [Trait("BusinessRule", "BOOK-4")]
    [Trait("BusinessRule", "BOOK-5")]
    public async Task BookingRedirectKeepsConfirmationAndShowsNoProblems()
    {
        var form = await _client.GetStringAsync("/Shipments/New");
        var tokenInput = Regex.Match(form, """<input\b[^>]*name="__RequestVerificationToken"[^>]*>""");
        Assert.True(tokenInput.Success);
        var token = Regex.Match(tokenInput.Value, @"value=""([^""]+)""");
        Assert.True(token.Success);
        using var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value),
            ["Form.RecipientName"] = "Test recipient",
            ["Form.Street"] = "Test street",
            ["Form.PostalCode"] = "000 00",
            ["Form.City"] = "Test city",
            ["Form.WeightKg"] = "1.5",
            ["Form.Service"] = "harbor-post/HP-ECO",
        });

        using var response = await _client.PostAsync("/Shipments/New", body);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var html = await _client.GetStringAsync(response.Headers.Location);
        Assert.Contains("GBL-104214 is booked with Harbor Post.", html);
        Assert.Contains("<h1>GBL-104214</h1>", html);
        Assert.Contains("Booked", html);
        Assert.Contains("No unresolved delivery problems.", Panel(html));
        var shipment = _factory.Services.GetRequiredService<ShipmentStore>().Find("GBL-104214")!;
        Assert.Empty(shipment.Events);
        Assert.Equal(1.5m, shipment.WeightKg);
        Assert.Equal(ShipmentStatus.Booked,
            _factory.Services.GetRequiredService<ProviderDirectory>().Describe(shipment).Status);
    }

    [Fact]
    [Trait("BusinessRule", "EXC-11")]
    public async Task UnknownShipmentStillReturnsNotFoundEvenIfExceptionDataIsUnavailable()
    {
        DeliveryExceptionTestData.Execute(_database, "ALTER TABLE delivery_exceptions RENAME TO unavailable_reports");

        using var response = await _client.GetAsync("/shipments/GBL-999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    [Trait("BusinessRule", "EXC-10")]
    [Trait("BusinessRule", "EXC-11")]
    public async Task VisitingDetailsDoesNotChangeBookingsTrackingReportsOrPlaybooks()
    {
        var before = DeliveryExceptionTestData.Snapshot(_database);

        _ = await _client.GetStringAsync("/shipments/GBL-104201");
        _ = await _client.GetStringAsync("/shipments/GBL-104211");

        Assert.Equal(before, DeliveryExceptionTestData.Snapshot(_database));
    }

    private static string Panel(string html) => Section(html, "delivery-exceptions");

    private static string Section(string html, string cssClass)
    {
        var match = Regex.Match(html, $"""<section class="{cssClass}"[^>]*>.*?</section>""", RegexOptions.Singleline);
        Assert.True(match.Success);
        return match.Value;
    }

    private sealed class RecordingLogger : ILogger<DetailsModel>
    {
        public List<(LogLevel Level, Exception? Error, string Message)> Entries { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, exception, formatter(state, exception)));
    }
}
