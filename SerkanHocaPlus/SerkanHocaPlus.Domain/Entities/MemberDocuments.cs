namespace Contracts;

/// <summary>The documents the website keeps for each member (stored by the API as JSON text, one row per kind).</summary>
public static class MemberDocuments
{
    public const string Addresses = "addresses";
    public const string Notifications = "notifications";
    public const string Details = "details";
    public const string Schedule = "schedule";

    public static IReadOnlyList<string> All { get; } = [Addresses, Notifications, Details, Schedule];

    /// <summary>Longest JSON text accepted for one document.</summary>
    public const int MaxLength = 100_000;

    /// <summary>Largest profile photo accepted (5 MB).</summary>
    public const int MaxPhotoBytes = 5 * 1024 * 1024;
}
