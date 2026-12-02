using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Snotra.Models;
using Terp.Hosting;

namespace Snotra.Configuration;

internal static class ServerMode
{
    public static async Task<int> RunAsync(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
        builder.Services.AddSingleton(new ServerArguments(args));

        builder.Setups()
            .Add<McpSetup>();

        await builder.Build().RunAsync();
        return 0;
    }
}
