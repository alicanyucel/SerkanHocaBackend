namespace Contracts;

// ---- Files handed in with homework: photos of the solved pages, or a PDF ----

/// <summary>The limits, the same on the website and in the API.</summary>
public static class HomeworkFiles
{
    public const int MaxPerHomework = 5;
    public const int MaxBytes = 16 * 1024 * 1024;

    /// <summary>JPG, PNG, WebP or PDF, judged by the file's first bytes (not its name); null for anything else.</summary>
    public static string? ContentType(ReadOnlySpan<byte> bytes) =>
        PhotoFormat.ContentType(bytes) ?? (bytes.StartsWith("%PDF-"u8) ? "application/pdf" : null);
}
