using System.Text;

namespace Snotra.Parsing.Html;

/// <summary>Whitespace rules of HTML text: runs collapse to one space, invisible characters disappear.</summary>
internal static class HtmlText
{
    private static readonly char[] _edge = [' ', '\n', '\t', '\r', '​', ' '];

    public static string Trim(string text) => text.Trim(_edge);

    public static bool EndsOpen(StringBuilder builder) => builder.Length == 0 || builder[^1] is ' ' or '\n';

    public static void Append(StringBuilder builder, string text, bool escapeBracket = false)
    {
        foreach (var character in text)
        {
            if (character is '​' or '‌' or '﻿' or '­')
            {
                continue;
            }

            if (character is ' ' or '\t' or '\n' or '\r' or '\f' or ' ')
            {
                if (!EndsOpen(builder))
                {
                    builder.Append(' ');
                }

                continue;
            }

            if (escapeBracket && character == ']')
            {
                builder.Append('\\');
            }

            builder.Append(character);
        }
    }

    public static string Collapse(string text)
    {
        var builder = new StringBuilder(text.Length);
        Append(builder, text);
        return Trim(builder.ToString());
    }
}
