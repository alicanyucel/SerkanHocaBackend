namespace SerkanHocaPlus.Domain.Entities;

// ---- Access codes the teacher makes: for a book, or for a lesson paid in person ----

/// <summary>One code; the member fields are filled once someone has used it.</summary>
public sealed class AccessCodeRow
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    /// <summary>The programme it opens (Product.Id).</summary>
    public string Program { get; set; } = "";
    public string Note { get; set; } = "";
    public int? MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public string MemberEmail { get; set; } = "";
    public DateTime? UsedAt { get; set; }
    public bool Used => MemberId is not null;
}
