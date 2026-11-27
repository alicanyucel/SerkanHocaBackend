namespace Contracts;

public sealed class BlogPostRequest
{
    /// <summary>The post being changed; empty for a new post. A post keeps its address when its title changes.</summary>
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Date { get; set; } = "";
    public string Summary { get; set; } = "";
    /// <summary>The text; an empty line starts a new paragraph.</summary>
    public string Body { get; set; } = "";
}
