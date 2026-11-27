namespace Contracts;

/// <summary>A copy of everything held about a member.</summary>
public sealed class MemberExport
{
    public string Name { get; set; } = "";
    public bool Verified { get; set; }
    /// <summary>The records as readable JSON.</summary>
    public string Json { get; set; } = "";
    public byte[]? Photo { get; set; }
    public string PhotoType { get; set; } = "";
    /// <summary>PDF files that are only this member's ("dosya:...").</summary>
    public List<string> MaterialFiles { get; set; } = [];
    /// <summary>Files the member sent in the live chat.</summary>
    public List<string> ChatFiles { get; set; } = [];
    /// <summary>The numbers of the files handed in with homework; their contents are asked for one by one.</summary>
    public List<int> HomeworkFiles { get; set; } = [];
}
