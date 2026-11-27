namespace Contracts;

/// <summary>Homework as the teacher gave it, with each student's state.</summary>
public sealed class HomeworkGroup
{
    public Guid GroupId { get; set; }
    public string Program { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Link { get; set; } = "";
    public DateTime? Due { get; set; }
    public DateTime Created { get; set; }
    public List<HomeworkItem> Items { get; set; } = [];
}
