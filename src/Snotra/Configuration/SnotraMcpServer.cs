using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Snotra.Models;
using Snotra.Tools;

namespace Snotra.Configuration;

/// <summary>The transport-independent part of the MCP server: options, tools and request filters. Needs <see cref="ActiveSources"/> and the documentation library in the container.</summary>
internal static class SnotraMcpServer
{
    private const string ServerName = "Snotra";

    public static IMcpServerBuilder AddSnotraMcpServer(this IServiceCollection services)
    {
        services.AddOptions<McpServerOptions>()
            .Configure<ActiveSources>((options, sources) =>
            {
                options.ServerInfo = new Implementation { Name = ServerName, Version = VersionInfo.Version };
                options.ServerInstructions = ServerInstructions.For(sources.Items);
            });

        return services
            .AddMcpServer()
            .WithTools<ListPagesTools>()
            .WithTools<SearchDocsTools>()
            .WithTools<ReadPageTools>()
            .WithRequestFilters(filters => filters.AddCallToolFilter(RequiredArguments.Filter));
    }
}
