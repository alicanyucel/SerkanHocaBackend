namespace SerkanHocaPlus.Domain.Entities;

public sealed class AccessCodeBatchResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public List<string> Codes { get; set; } = [];
}
