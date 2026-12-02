namespace Snotra.Models;

/// <summary>The outcome of reading one page: its text, or null text with the reason when a fetch was tried and failed.</summary>
public sealed record PageRead(string? Text, string? Problem = null)
{
    public static PageRead Of(string? text) => new(text);
}
