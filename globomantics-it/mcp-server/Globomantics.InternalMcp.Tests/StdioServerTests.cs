using System.IO.Pipelines;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Globomantics.InternalMcp.Tests;

public class StdioServerTests
{
    [Fact]
    public async Task ExposesExactlyTwoReadOnlyTools()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var connection = await Connect(timeout.Token);

        var tools = await connection.Client.ListToolsAsync(cancellationToken: timeout.Token);

        Assert.Equal(["get_business_rules", "get_database_schema"], tools.Select(tool => tool.Name).Order());
        Assert.All(tools, tool => Assert.True(tool.ProtocolTool.Annotations?.ReadOnlyHint));
    }

    [Theory]
    [InlineData("get_database_schema", "database-schema.md")]
    [InlineData("get_business_rules", "business-rules.md")]
    public async Task ToolReturnsItsBuiltInDocument(string tool, string fixture)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var connection = await Connect(timeout.Token);

        var result = await connection.Client.CallToolAsync(tool, cancellationToken: timeout.Token);

        Assert.False(result.IsError == true);
        Assert.Equal(File.ReadAllText(Fixtures.Path(fixture)), Assert.Single(result.Content.OfType<TextContentBlock>()).Text);
    }

    private static async Task<ServerConnection> Connect(CancellationToken cancellationToken)
    {
        var clientToServer = new Pipe();
        var serverToClient = new Pipe();

        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddInternalMcpServer()
            .WithStreamServerTransport(clientToServer.Reader.AsStream(), serverToClient.Writer.AsStream());
        var server = builder.Build();
        await server.StartAsync(cancellationToken);

        var transport = new StreamClientTransport(
            clientToServer.Writer.AsStream(),
            serverToClient.Reader.AsStream());
        var client = await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);

        return new ServerConnection(server, client);
    }

    private sealed class ServerConnection(IHost server, McpClient client) : IAsyncDisposable
    {
        public McpClient Client { get; } = client;

        public async ValueTask DisposeAsync()
        {
            await Client.DisposeAsync();
            await server.StopAsync();
            server.Dispose();
        }
    }
}
