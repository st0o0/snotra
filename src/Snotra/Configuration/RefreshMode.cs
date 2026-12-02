using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Snotra.Sources;
using Terp.Hosting;

namespace Snotra.Configuration;

internal static class RefreshMode
{
    public static async Task<int> RunAsync()
    {
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cancellation.Cancel();
        };

        var builder = Host.CreateApplicationBuilder();
        builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
        builder.Setups()
            .Add<RefreshSetup>();

        using var host = builder.Build();
        var command = host.Services.GetRequiredService<RefreshCommand>();
        return await command.RunAsync(Directory.GetCurrentDirectory(), cancellation.Token);
    }
}
