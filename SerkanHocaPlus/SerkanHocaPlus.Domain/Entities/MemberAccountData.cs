namespace Contracts;

/// <summary>Everything stored for one member, except the photo itself.</summary>
public sealed class MemberAccountData
{
    /// <summary>Kind (see <see cref="MemberDocuments"/>) → JSON text. A kind that was never saved is absent.</summary>
    public Dictionary<string, string> Documents { get; set; } = [];
    public bool HasPhoto { get; set; }
}
