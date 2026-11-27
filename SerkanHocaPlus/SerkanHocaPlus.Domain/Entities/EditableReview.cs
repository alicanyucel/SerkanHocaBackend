namespace Contracts;

public sealed class EditableReview
{
    /// <summary>0 for a new review.</summary>
    public int Id { get; set; }
    public string Name { get; set; } = "";
    /// <summary>See <see cref="ReviewRoles"/>; empty when not stated.</summary>
    public string Role { get; set; } = "";
    public string City { get; set; } = "";
    public string Date { get; set; } = "";
    public string Text { get; set; } = "";
    /// <summary>Only approved reviews are shown on the site.</summary>
    public bool Approved { get; set; } = true;
    /// <summary>Sent by a visitor and not yet approved or rejected.</summary>
    public bool Pending { get; set; }
    /// <summary>The visitor's e-mail (empty for reviews the teacher wrote in).</summary>
    public string Email { get; set; } = "";
}
