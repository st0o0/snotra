using System.Text.Json;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Snotra.Configuration;

/// <summary>Answers a call that lacks a required argument with a text naming the tool and the missing arguments, instead of the SDK's generic invocation error.</summary>
internal static class RequiredArguments
{
    public static McpRequestHandler<CallToolRequestParams, CallToolResult> Filter(McpRequestHandler<CallToolRequestParams, CallToolResult> next) =>
        async (context, cancellationToken) =>
        {
            var name = context.Params?.Name;
            var tool = name is null ? null : context.Server.ServerOptions.ToolCollection?.FirstOrDefault(t => t.ProtocolTool.Name == name);
            if (tool is not null)
            {
                var missing = Missing(tool.ProtocolTool.InputSchema, context.Params?.Arguments);
                if (missing.Count > 0)
                {
                    return new CallToolResult
                    {
                        IsError = true,
                        Content = [new TextContentBlock { Text = Message(name!, missing) }],
                    };
                }
            }

            return await next(context, cancellationToken);
        };

    internal static string Message(string tool, IReadOnlyList<string> missing) =>
        $"{tool} needs the argument{(missing.Count == 1 ? string.Empty : "s")} {string.Join(", ", missing.Select(m => $"'{m}'"))}.";

    private static List<string> Missing(JsonElement schema, IDictionary<string, JsonElement>? arguments)
    {
        var missing = new List<string>();
        if (schema.ValueKind != JsonValueKind.Object ||
            !schema.TryGetProperty("required", out var required) ||
            required.ValueKind != JsonValueKind.Array)
        {
            return missing;
        }

        foreach (var entry in required.EnumerateArray())
        {
            var argument = entry.GetString();
            if (argument is not null && (arguments is null || !arguments.ContainsKey(argument)))
            {
                missing.Add(argument);
            }
        }

        return missing;
    }
}
