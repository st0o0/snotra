using Microsoft.Extensions.DependencyInjection;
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

        services
            .AddMcpServer(options =>
            {
                options.ServerInstructions =
                    "snotra serves the project's documentation sites (conventions and library docs) from a local cache. " +
                    "Use search_docs first when you need to know how something is done, then read_page with the returned source, path and heading for the full text. " +
                    "Use list_pages to see what a source covers or to find a page path.";
            })
            .WithStdioServerTransport()
            .WithTools<ListPagesTools>()
            .WithTools<SearchDocsTools>()
            .WithTools<ReadPageTools>();
    }
}
