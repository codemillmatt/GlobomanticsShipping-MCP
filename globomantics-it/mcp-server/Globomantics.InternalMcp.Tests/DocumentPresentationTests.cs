namespace Globomantics.InternalMcp.Tests;

public class DocumentPresentationTests
{
    [Theory]
    [InlineData("business-rules.md")]
    [InlineData("database-schema.md")]
    public void DocumentsDoNotDescribeThemselvesAsCourseFixtures(string fixture)
    {
        var document = File.ReadAllText(Fixtures.Path(fixture));

        Assert.DoesNotContain("course", document, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("synthetic", document, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("mock", document, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("not production", document, StringComparison.OrdinalIgnoreCase);
    }
}
