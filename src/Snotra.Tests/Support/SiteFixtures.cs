namespace Snotra.Tests.Support;

internal static class SiteFixtures
{
    public static string ReadText(string site, string relativePath) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", site, relativePath));

    public static void Serve(StubHttpMessageHandler handler, string site, string baseUrl)
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Fixtures", site);
        foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(root, file).Replace(Path.DirectorySeparatorChar, '/');
            var served = relative.StartsWith("pages/", StringComparison.Ordinal) ? relative["pages".Length..] : "/" + relative;
            handler.Serve(baseUrl.TrimEnd('/') + served, File.ReadAllText(file), $"\"{relative}-v1\"");
        }
    }

    public static string Etag(string relativePath) => $"\"{relativePath}-v1\"";
}
