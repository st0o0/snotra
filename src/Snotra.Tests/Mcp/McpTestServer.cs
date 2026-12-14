using System.IO.Pipelines;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Snotra.Configuration;
using Snotra.Models;
using Snotra.Tests.Support;

namespace Snotra.Tests.Mcp;

/// <summary>The real server composition (<see cref="SnotraMcpServer"/>) over two in-memory pipes, with a real <see cref="McpClient"/> connected to it.</summary>
internal sealed class McpTestServer : IAsyncDisposable
{
    private readonly IHost _host;
    private readonly Pipe _clientToServer = new();
    private readonly Pipe _serverToClient = new();

    private McpTestServer(IHost host, McpClient client, Pipe clientToServer, Pipe serverToClient)
    {
        _host = host;
        Client = client;
        _clientToServer = clientToServer;
        _serverToClient = serverToClient;
    }

    public McpClient Client { get; }

    public static async Task<McpTestServer> StartAsync(IReadOnlyList<FakeDocSource> sources, CancellationToken cancellationToken)
    {
        var clientToServer = new Pipe();
        var serverToClient = new Pipe();

        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddSingleton(new ActiveSources([.. sources.Select(s => s.Definition)]));
        builder.Services.AddSingleton(FakeLibrary.Build([.. sources]));
        builder.Services
            .AddSnotraMcpServer()
            .WithStreamServerTransport(clientToServer.Reader.AsStream(), serverToClient.Writer.AsStream());

        var host = builder.Build();
        await host.StartAsync(cancellationToken);

        var transport = new StreamClientTransport(clientToServer.Writer.AsStream(), serverToClient.Reader.AsStream());
        var client = await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
        return new McpTestServer(host, client, clientToServer, serverToClient);
    }

    public async ValueTask DisposeAsync()
    {
        await Client.DisposeAsync();
        await _host.StopAsync(CancellationToken.None);
        _host.Dispose();
        await _clientToServer.Writer.CompleteAsync();
        await _clientToServer.Reader.CompleteAsync();
        await _serverToClient.Writer.CompleteAsync();
        await _serverToClient.Reader.CompleteAsync();
    }
}
