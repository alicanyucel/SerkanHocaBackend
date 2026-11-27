namespace Contracts;

public static class PhotoFormat
{
    /// <summary>"image/png", "image/jpeg" or "image/webp" judged by the file's first bytes; null for anything else.</summary>
    public static string? ContentType(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith((ReadOnlySpan<byte>)[137, 80, 78, 71, 13, 10, 26, 10])) return "image/png";
        if (bytes.StartsWith((ReadOnlySpan<byte>)[255, 216, 255])) return "image/jpeg";
        if (bytes.Length >= 12 && bytes[..4].SequenceEqual("RIFF"u8) && bytes[8..12].SequenceEqual("WEBP"u8)) return "image/webp";
        return null;
    }
}
