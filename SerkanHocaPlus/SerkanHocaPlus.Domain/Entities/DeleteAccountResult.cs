namespace Contracts;

/// <summary>What was removed, so the website can delete the files that belong to it and say so by e-mail.</summary>
public sealed class DeleteAccountResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    /// <summary>The weekly hours that became free ("Salı 18:00").</summary>
    public List<string> FreedHours { get; set; } = [];
    /// <summary>PDF files that were only this member's ("dosya:...").</summary>
    public List<string> MaterialFiles { get; set; } = [];
    /// <summary>Files the member sent in the live chat.</summary>
    public List<string> ChatFiles { get; set; } = [];
}
