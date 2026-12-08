using Microsoft.Extensions.DependencyInjection;

namespace Globomantics.InternalMcp;

public static class InternalServer
{
    public static string ReadDocument(string name)
    {
        using var stream = typeof(InternalServer).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The server package does not contain {name}.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static IMcpServerBuilder AddInternalMcpServer(this IServiceCollection services) =>
        services.AddMcpServer(options =>
            {
                options.ServerInfo = new() { Name = "globomantics-internal", Version = "1.0.1" };
            })
            .WithTools<InternalTools>();
}
