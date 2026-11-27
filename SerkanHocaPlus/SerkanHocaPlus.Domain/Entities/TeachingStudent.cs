namespace Contracts;

/// <summary>A student as the teacher's panel lists them.</summary>
public sealed class TeachingStudent
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime JoinedAt { get; set; }
    /// <summary>The e-mail address has been confirmed.</summary>
    public bool Verified { get; set; }
    /// <summary>Programmes they may use (approved/paid orders, access codes, teacher's stage).</summary>
    public List<string> Programs { get; set; } = [];
}
