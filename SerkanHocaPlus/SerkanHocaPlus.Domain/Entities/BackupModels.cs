namespace Contracts;

/// <summary>How the database backups are doing.</summary>
public sealed class BackupStatus
{
    /// <summary>Backups are taken by themselves.</summary>
    public bool Automatic { get; set; }
    public int EveryHours { get; set; } = 24;
    public string Folder { get; set; } = "";
    public int Count { get; set; }
    /// <summary>When the newest backup was written (Turkish time); null when there is none.</summary>
    public DateTime? Last { get; set; }
    /// <summary>Size of the newest backup.</summary>
    public long Bytes { get; set; }
    /// <summary>Why the last try failed; empty when it worked.</summary>
    public string Error { get; set; } = "";

    /// <summary>Something to tell the teacher: a failed try, or automatic backups that stopped arriving.</summary>
    public bool Troubled(DateTime now) => Error.Length > 0 || (Automatic && Last is DateTime last && now - last > TimeSpan.FromHours(EveryHours * 2));
}
