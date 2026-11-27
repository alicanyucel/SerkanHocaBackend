namespace Contracts;

public sealed class ProgramStage
{
    /// <summary>The "Temel Eğitim Evreleri".</summary>
    public const int Last = 6;

    public string Program { get; set; } = "";
    /// <summary>1-6; 0 = not decided yet ("Seviye tespiti bekleniyor").</summary>
    public int Stage { get; set; }
    public string Note { get; set; } = "";
    /// <summary>When the stage or note was last saved; null when there is no record.</summary>
    public DateTime? Updated { get; set; }
    /// <summary>No order or access code opens the programme: removing the record closes it.</summary>
    public bool OnlyByRecord { get; set; }
}
