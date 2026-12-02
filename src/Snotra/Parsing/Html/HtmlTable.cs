using System.Text;

namespace Snotra.Parsing.Html;

/// <summary>Writes an HTML table as a markdown pipe table. The first row is the header; spanning cells keep their text and pad the columns they cover.</summary>
internal static class HtmlTable
{
    private const int MaxColumnSpan = 32;

    public static string? Write(HtmlNode table, HtmlInline inline)
    {
        var rows = new List<List<string>>();
        CollectRows(table, inline, rows);
        var columns = rows.Count == 0 ? 0 : rows.Max(r => r.Count);
        if (columns == 0)
        {
            return null;
        }

        var builder = new StringBuilder();
        for (var i = 0; i < rows.Count; i++)
        {
            builder.Append('|');
            for (var column = 0; column < columns; column++)
            {
                builder.Append(' ').Append(column < rows[i].Count ? rows[i][column] : string.Empty).Append(" |");
            }

            builder.Append('\n');
            if (i == 0)
            {
                builder.Append('|').Append(string.Concat(Enumerable.Repeat(" --- |", columns))).Append('\n');
            }
        }

        return builder.ToString().TrimEnd('\n');
    }

    private static void CollectRows(HtmlNode node, HtmlInline inline, List<List<string>> rows)
    {
        foreach (var child in node.Children)
        {
            if (child.IsText || HtmlNoise.IsRemoved(child) || child.Tag is "table" or "caption")
            {
                continue;
            }

            if (child.Tag == "tr")
            {
                var cells = ReadCells(child, inline);
                if (cells.Count > 0)
                {
                    rows.Add(cells);
                }
            }
            else
            {
                CollectRows(child, inline, rows);
            }
        }
    }

    private static List<string> ReadCells(HtmlNode row, HtmlInline inline)
    {
        var cells = new List<string>();
        foreach (var cell in row.Children.Where(c => c.Tag is "td" or "th" && !HtmlNoise.IsRemoved(c)))
        {
            cells.Add(HtmlText.Collapse(inline.Text(cell)).Replace("|", "\\|", StringComparison.Ordinal));
            var span = int.TryParse(cell.Attribute("colspan"), out var requested) ? Math.Clamp(requested, 1, MaxColumnSpan) : 1;
            cells.AddRange(Enumerable.Repeat(string.Empty, span - 1));
        }

        return cells;
    }
}
