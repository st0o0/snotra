namespace Snotra.Lookup;

internal static class PathSuggester
{
    public static IReadOnlyList<string> Closest(IEnumerable<string> paths, string wanted, int count)
    {
        var target = Normalize(wanted);
        return [.. paths
            .OrderBy(p => Distance(Normalize(p), target))
            .ThenBy(p => p, StringComparer.Ordinal)
            .Take(count)];
    }

    private static string Normalize(string path) => path.Trim().TrimStart('/').ToLowerInvariant();

    private static int Distance(string left, string right)
    {
        var previous = new int[right.Length + 1];
        var current = new int[right.Length + 1];
        for (var j = 0; j <= right.Length; j++)
        {
            previous[j] = j;
        }

        for (var i = 1; i <= left.Length; i++)
        {
            current[0] = i;
            for (var j = 1; j <= right.Length; j++)
            {
                var cost = left[i - 1] == right[j - 1] ? 0 : 1;
                current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1), previous[j - 1] + cost);
            }

            (previous, current) = (current, previous);
        }

        return previous[right.Length];
    }
}
