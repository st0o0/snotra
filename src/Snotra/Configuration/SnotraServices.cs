using System.IO.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Snotra.Sources;
using Snotra.Sources.Kinds.Docfx;
using Snotra.Sources.Kinds.Html;
using Snotra.Sources.Kinds.Llms;
using Snotra.Sources.Kinds.Negotiated;

namespace Snotra.Configuration;

public static class SnotraServices
{
    public static IServiceCollection AddSnotraCore(this IServiceCollection services)
    {
        services.AddOptions();
        services.TryAddSingleton<IFileSystem>(new FileSystem());
        services.TryAddSingleton(TimeProvider.System);
        services.Configure<SnotraOptions>(SnotraOptions.BindFromEnvironment());

        services.AddSingleton<SourceRegistry>();
        services.AddSingleton<IDocSourceKind, LlmsSourceKind>();
        services.AddSingleton<IDocSourceKind, DocfxSourceKind>();
        services.AddSingleton<IDocSourceKind, NegotiatedSourceKind>();
        services.AddSingleton<IDocSourceKind, HtmlSourceKind>();
        services.AddSingleton<DocSourceFactory>();
        services.AddSingleton(sp => new SourceStore(
            sp.GetRequiredService<IFileSystem>(),
            sp.GetRequiredService<IOptions<SnotraOptions>>().Value.CacheRoot,
            sp.GetService<ILogger<SourceStore>>()));

        return services;
    }

    public static IServiceCollection AddSnotraFetching(this IServiceCollection services)
    {
        services.AddHttpClient<ConditionalFetcher>(client =>
            client.DefaultRequestHeaders.UserAgent.ParseAdd($"snotra/{VersionInfo.Version}"));
        services.AddSingleton<KindProber>();
        services.AddSingleton<SourceRefresher>();

        return services;
    }
}
