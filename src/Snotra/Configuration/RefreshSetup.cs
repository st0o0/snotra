using Microsoft.Extensions.DependencyInjection;
using Snotra.Sources;
using Terp.Hosting;

namespace Snotra.Configuration;

public sealed class RefreshSetup : ISetup<IServiceCollection>
{
    public void Setup(IServiceCollection services, SetupContext context)
    {
        services.AddSnotraCore();
        services.AddSnotraFetching();

        services.AddSingleton(sp => new RefreshCommand(
            sp.GetRequiredService<SourceRegistry>(),
            sp.GetRequiredService<SourceRefresher>(),
            Console.Out));
    }
}
