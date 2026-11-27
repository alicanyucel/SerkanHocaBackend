namespace Contracts;

/// <summary>The parts of the site's content the teacher can change in the panel (/yonetim/icerik).</summary>
public sealed class EditableContent
{
    public List<EditableLesson> Lessons { get; set; } = [];
    public List<BlogPost> Posts { get; set; } = [];
    public List<FaqItem> Faq { get; set; } = [];
    public List<EditableReview> Reviews { get; set; } = [];
    public HomeContent Home { get; set; } = new();
    public NavigationContent Navigation { get; set; } = new();
    public ContactContent Contact { get; set; } = new();
}
