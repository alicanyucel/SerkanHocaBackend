namespace SerkanHocaPlus.Domain.Entities;

public sealed class AccessCodeBatch
{
    public const int Largest = 200;

    public string Program { get; set; } = "";
    public int Count { get; set; }
    /// <summary>What they are for, e.g. "Kitap baskısı" or who paid; only the teacher sees it.</summary>
    public string Note { get; set; } = "";
}
