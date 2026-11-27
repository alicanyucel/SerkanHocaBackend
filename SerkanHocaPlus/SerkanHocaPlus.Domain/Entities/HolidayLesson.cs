namespace Contracts;

/// <summary>A lesson a holiday takes away (or gives back).</summary>
public sealed class HolidayLesson
{
    public string Program { get; set; } = "";
    public DateTime Start { get; set; }
    /// <summary>A make-up time the student had picked; they have to pick again.</summary>
    public bool Makeup { get; set; }
}
