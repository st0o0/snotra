using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Server;
using Snotra.Lookup;
using Snotra.Models;
using Snotra.Sources;
using Snotra.Tools;
using Terp.Hosting;

namespace Snotra.Configuration;

public sealed class McpSetup : ISetup<IServiceCollection>
{
    public void Setup(IServiceCollection services, SetupContext context)
    {
        services.AddSnotraCore();
        services.AddSnotraFetching();

        services.AddSingleton(sp => new ActiveSources(
            sp.GetRequiredService<SourceRegistry>().Load(
                Directory.GetCurrentDirectory(),
                sp.GetRequiredService<ServerArguments>().Urls)));

        services.AddSingleton<DocumentationLibrary>();
        services.AddHostedService<SourceRefreshService>();

        services.AddOptions<McpServerOptions>()
            .Configure<ActiveSources>((options, sources) => options.ServerInstructions = ServerInstructions.For(sources.Items));

        services
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithTools<ListPagesTools>()
            .WithTools<SearchDocsTools>()
            .WithTools<ReadPageTools>();
    }
}
