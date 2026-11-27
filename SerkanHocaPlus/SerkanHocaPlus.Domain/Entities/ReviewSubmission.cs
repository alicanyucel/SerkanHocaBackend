namespace Contracts;

/// <summary>A review a visitor sends from the website. It is shown only after the teacher approves it.</summary>
public sealed class ReviewSubmission
{
    public string Name { get; set; } = "";
    /// <summary>See <see cref="ReviewRoles"/>.</summary>
    public string Role { get; set; } = "";
    public string City { get; set; } = "";
    public string Email { get; set; } = "";
    public string Text { get; set; } = "";
}
