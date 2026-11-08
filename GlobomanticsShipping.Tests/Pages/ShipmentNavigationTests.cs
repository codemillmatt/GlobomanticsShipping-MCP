using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;
using GlobomanticsShipping.Pages;
using GlobomanticsShipping.Tests.Support;
using Microsoft.Data.Sqlite;

namespace GlobomanticsShipping.Tests.Pages;

public class ShipmentNavigationTests : IDisposable
{
    private readonly TestAppFactory _factory = new();
    private readonly HttpClient _client;

    public ShipmentNavigationTests()
    {
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public void ExistingDatabaseIsOpenedOnStartupBeforeTheFirstRequest()
    {
        using var factory = new TestAppFactory();
        Assert.True(File.Exists(factory.DatabasePath));

        _ = factory.Server;

        Assert.True(File.Exists(factory.DatabasePath));
    }

    [Fact]
    public void MissingDatabaseFailsAtStartupWithoutCreatingIt()
    {
        var path = Path.Combine(Path.GetTempPath(), $"missing-operations-{Guid.NewGuid():N}.db");
        using var factory = new TestAppFactory(path);
        var error = Assert.Throws<InvalidOperationException>(() => factory.Server);
        Assert.Contains(path, error.Message);
        Assert.Contains("README.md", error.Message);
        Assert.False(File.Exists(path));
    }

    [Fact]
    public void InvalidDatabaseFailsAtStartupWithoutReplacingIt()
    {
        var path = Path.Combine(Path.GetTempPath(), $"invalid-operations-{Guid.NewGuid():N}.db");
        File.WriteAllText(path, "not a database");
        try
        {
            using var factory = new TestAppFactory(path);
            var error = Assert.Throws<InvalidOperationException>(() => factory.Server);
            Assert.Contains(path, error.Message);
            Assert.Contains("README.md", error.Message);
            Assert.Equal("not a database", File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void IncompatibleDatabaseVersionFailsAtStartupWithoutReplacingIt()
    {
        var path = Path.Combine(Path.GetTempPath(), $"incompatible-operations-{Guid.NewGuid():N}.db");
        try
        {
            using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = path,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Pooling = false,
            }.ToString()))
            {
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = "PRAGMA user_version = 2";
                command.ExecuteNonQuery();
            }

            var original = File.ReadAllBytes(path);
            using var factory = new TestAppFactory(path);
            var error = Assert.Throws<InvalidOperationException>(() => factory.Server);
            Assert.Contains(path, error.Message);
            Assert.Contains("README.md", error.Message);
            Assert.Contains("version is 2", error.Message);
            Assert.Contains("requires version 1", error.Message);
            Assert.Contains("version is 2", error.InnerException!.Message);
            Assert.Equal(original, File.ReadAllBytes(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Providers")]
    [InlineData("/Shipments/New")]
    [InlineData("/shipments/GBL-104201")]
    [InlineData("/Error")]
    public async Task PagesDisplayTheAppName(string path)
    {
        var html = await _client.GetStringAsync(path);

        Assert.Matches(@"<title>[^<]*\| Globomantics Shipping</title>", html);
        var brand = Regex.Match(html, """<a class="brand"[^>]*>(.*?)</a>""", RegexOptions.Singleline);
        Assert.True(brand.Success);
        Assert.Contains("Globomantics Shipping", brand.Groups[1].Value);
    }

    public static IEnumerable<object?[]> Filters =>
        from view in IndexModel.Views
        from provider in new[] { null, "harbor-post", "greyvall-couriers", "havsgren-lines" }
        select new object?[] { view.Key, provider };

    [Theory]
    [MemberData(nameof(Filters))]
    public async Task BackToShipmentsPreservesFiltersAndSelectedTab(string show, string? provider)
    {
        var listUrl = QueryHelpers.AddQueryString("/", new Dictionary<string, string?>
        {
            ["show"] = show,
            ["provider"] = provider,
        });
        var listHtml = await _client.GetStringAsync(listUrl);
        var detailLinks = Links(listHtml, "reference");

        if (detailLinks.Length == 0)
        {
            Assert.Contains("No shipments match this filter.", listHtml);
            return;
        }

        foreach (var detailLink in detailLinks)
        {
            var detailsHtml = await _client.GetStringAsync(detailLink);
            var backLink = Assert.Single(Links(detailsHtml, "back"));
            var query = QueryHelpers.ParseQuery(new Uri(_client.BaseAddress!, backLink).Query);

            Assert.Equal(show, query["show"].ToString());
            Assert.Equal(provider ?? "", query.GetValueOrDefault("provider").ToString());

            var returnedHtml = await _client.GetStringAsync(backLink);
            Assert.Equal(detailLinks, Links(returnedHtml, "reference"));

            var tabsHtml = Regex.Match(returnedHtml, """<nav class="tabs"[^>]*>.*?</nav>""", RegexOptions.Singleline).Value;
            var selectedTab = Assert.Single(Regex.Matches(tabsHtml, """<a\b[^>]*aria-current="page"[^>]*>""")
                .Cast<Match>());
            var tabHref = WebUtility.HtmlDecode(Regex.Match(selectedTab.Value, @"href=""([^""]+)""").Groups[1].Value);
            var tabQuery = QueryHelpers.ParseQuery(new Uri(_client.BaseAddress!, tabHref).Query);
            Assert.Equal(show, tabQuery["show"].ToString());
            Assert.Equal(provider ?? "", tabQuery.GetValueOrDefault("provider").ToString());

            var selectedProviders = Regex.Matches(returnedHtml, """<option\b[^>]*selected="selected"[^>]*>""")
                .Cast<Match>();
            if (provider is null)
            {
                Assert.Empty(selectedProviders);
                Assert.Contains("""<option value="">All providers</option>""", returnedHtml);
            }
            else
            {
                var selectedProvider = Assert.Single(selectedProviders);
                var selectedValue = WebUtility.HtmlDecode(Regex.Match(selectedProvider.Value, @"value=""([^""]*)""").Groups[1].Value);
                Assert.Equal(provider, selectedValue);
            }
        }
    }

    [Fact]
    public async Task DirectDetailsLinkReturnsToAllShipments()
    {
        var detailsHtml = await _client.GetStringAsync("/shipments/GBL-104201");
        var backLink = Assert.Single(Links(detailsHtml, "back"));
        var query = QueryHelpers.ParseQuery(new Uri(_client.BaseAddress!, backLink).Query);

        Assert.Equal("all", query["show"].ToString());
        Assert.False(query.ContainsKey("provider"));
        var returnedHtml = await _client.GetStringAsync(backLink);
        Assert.Equal(Links(await _client.GetStringAsync("/"), "reference"), Links(returnedHtml, "reference"));
    }

    [Fact]
    public async Task DetailsPageShowsTrackingWithoutAnExceptionsPanel()
    {
        var html = await _client.GetStringAsync("/shipments/GBL-104211");

        Assert.Contains("GBL-104211", html);
        Assert.Contains("Tracking", html);
        Assert.DoesNotContain("Delivery exceptions", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("No unresolved delivery problems.", html);
    }

    private static string[] Links(string html, string cssClass) =>
        Regex.Matches(html, $"""<a\b[^>]*class="{cssClass}"[^>]*href="([^"]+)"[^>]*>""")
            .Select(match => WebUtility.HtmlDecode(match.Groups[1].Value))
            .ToArray();
}
