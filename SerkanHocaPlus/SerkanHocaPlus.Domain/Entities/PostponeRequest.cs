namespace Contracts;

/// <summary>A waiting request as the teacher's panel lists it.</summary>
public sealed class PostponeRequest
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Program { get; set; } = "";
    public DateTime Start { get; set; }
    public string Reason { get; set; } = "";
}
