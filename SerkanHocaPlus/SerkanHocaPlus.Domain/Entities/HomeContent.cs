namespace Contracts;

/// <summary>The texts of the home page, section by section.</summary>
public sealed class HomeContent
{
    public HeroInfo Hero { get; set; } = new();
    /// <summary>The scrolling topic names, one per line (saved into the hero).</summary>
    public string Topics { get; set; } = "";
    public StatsInfo Stats { get; set; } = new();
    /// <summary>Only the headings; the lessons themselves are edited under "Dersler".</summary>
    public SectionHead Programs { get; set; } = new();
    public PartnersInfo Phases { get; set; } = new();
    /// <summary>Only the headings; the reviews themselves are edited under "Öğrenci Yorumları".</summary>
    public SectionHead Reviews { get; set; } = new();
    public PlatformInfo Platform { get; set; } = new();
    public CallbackInfo Callback { get; set; } = new();
}
