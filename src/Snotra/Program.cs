using Snotra.Configuration;

if (args is ["refresh", ..])
{
    return await RefreshMode.RunAsync();
}

return await ServerMode.RunAsync(args);
