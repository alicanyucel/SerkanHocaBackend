namespace Contracts;

/// <summary>A handed-in file, without its contents.</summary>
public sealed class HomeworkFileInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ContentType { get; set; } = "";
    public int Size { get; set; }
    public DateTime Uploaded { get; set; }
    /// <summary>The day it will be removed; null when files are kept.</summary>
    public DateTime? Expires { get; set; }
}
