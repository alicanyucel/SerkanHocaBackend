namespace Contracts;

/// <summary>Content of the inner pages (Dersler, Ders Paneli, Başarılar, Faydalı Araçlar...).</summary>
public sealed class PagesInfo
{
    public PageHead Lessons { get; set; } = new();
    /// <summary>Extra details per lesson, keyed by the lesson code (Product.Id).</summary>
    public Dictionary<string, LessonDetail> LessonDetails { get; set; } = [];
    public List<LessonCategory> LessonCategories { get; set; } = [];
    public PanelPage Panel { get; set; } = new();
    public SuccessPage Success { get; set; } = new();
    public PageHead Reviews { get; set; } = new();
    public TrialPage Trial { get; set; } = new();
    public PlacementPage Placement { get; set; } = new();
    public FormulaPage Formulas { get; set; } = new();
    public NetCalcPage NetCalc { get; set; } = new();
    public GuidePage Guide { get; set; } = new();
    public CalendarPage Calendar { get; set; } = new();
    public CampaignPage Campaigns { get; set; } = new();
    public BlogPage Blog { get; set; } = new();
    public QuestionPage Questions { get; set; } = new();
    public AboutPage About { get; set; } = new();
    public FaqPage Faq { get; set; } = new();
    public PackagesPage Packages { get; set; } = new();
    public BooksPage Books { get; set; } = new();
    public FreeResourcesPage FreeResources { get; set; } = new();
    public TopicsPage Topics { get; set; } = new();
    public StudentPanelInfo StudentPanel { get; set; } = new();
    /// <summary>Legal texts (/yasal/...): privacy, consent, cookies... Sample wording: have them checked before going live.</summary>
    public List<LegalDoc> Legal { get; set; } = [];
}

public sealed class PackagesPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<PackageItem> Items { get; set; } = [];
    public string Note { get; set; } = "";
}

public sealed class PackageItem
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Badge { get; set; } = "";
    public string Lessons { get; set; } = "";
    public string Price { get; set; } = "";
    public List<string> Features { get; set; } = [];
    public bool Highlight { get; set; }
}

public sealed class BooksPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<BookItem> Items { get; set; } = [];
    public string Note { get; set; } = "";
}

public sealed class BookItem
{
    public string Title { get; set; } = "";
    public string Level { get; set; } = "";
    public string Description { get; set; } = "";
    public string Color { get; set; } = "#5b16c9";
}

public sealed class FreeResourcesPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<LinkCard> Items { get; set; } = [];
}

public sealed class LinkCard
{
    public string Icon { get; set; } = "";
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
    public string Href { get; set; } = "#";
}

public sealed class LegalDoc
{
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Updated { get; set; } = "";
    public List<string> Paragraphs { get; set; } = [];
}

public sealed class TopicsPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<TopicLesson> Items { get; set; } = [];
}

public sealed class TopicLesson
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Level { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<string> Points { get; set; } = [];
    public string Example { get; set; } = "";
    public string Solution { get; set; } = "";
}

/// <summary>The band at the top of an inner page.</summary>
/// <summary>A page that starts with a heading and a short description.</summary>
public interface IHasPageHead
{
    PageHead Head { get; }
}

public sealed class PageHead
{
    public string Kicker { get; set; } = "";
    public string Title { get; set; } = "";
    public string TitleHighlight { get; set; } = "";
    public string Description { get; set; } = "";
}

public sealed class LessonCategory
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
}

public sealed class LessonDetail
{
    public string Category { get; set; } = "";
    /// <summary>Monthly price in TL (KDV dahil), used by the basket.</summary>
    public decimal Amount { get; set; }
    public string Price { get; set; } = "";
    public string PriceNote { get; set; } = "";
    /// <summary>How many lessons one purchase of the package gives; 0 = the number in the package text ("Aylık 8 ders").</summary>
    public int LessonCount { get; set; }
    public int Lessons() => LessonCount > 0 ? LessonCount
        : int.TryParse(System.Text.RegularExpressions.Regex.Match(Price, @"(\d{1,3})\s*ders", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Groups[1].Value, out var n) ? n : 0;
    public string Level { get; set; } = "";
    public List<string> Topics { get; set; } = [];
    public List<string> Includes { get; set; } = [];
    public List<ScheduleRow> Schedule { get; set; } = [];
    public List<FaqItem> Faq { get; set; } = [];
}

public sealed class ScheduleRow
{
    public string Day { get; set; } = "";
    public string Time { get; set; } = "";
}

public sealed class FaqItem
{
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
}

public sealed class CardItem
{
    public string Icon { get; set; } = "";
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
}

public sealed class StepItem
{
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
}

public sealed class PanelPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<CardItem> Features { get; set; } = [];
    public List<StepItem> Steps { get; set; } = [];
}

/// <summary>The "Temel Eğitim Evrelerimiz" page (/egitim-evreleri).</summary>
public sealed class SuccessPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<PhaseStep> Phases { get; set; } = [];
}

public sealed class PhaseStep
{
    public string Icon { get; set; } = "";
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
    public List<string> Points { get; set; } = [];
}

public sealed class TrialPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<string> Benefits { get; set; } = [];
    public List<StepItem> Steps { get; set; } = [];
}

/// <summary>The online placement test (/seviye-testi). The visitor solves it on the site; nothing is stored unless they ask to be rung.</summary>
public sealed class PlacementPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<PlacementTest> Tests { get; set; } = [];
    public string Note { get; set; } = "";
}

public sealed class PlacementTest
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public List<PlacementQuestion> Questions { get; set; } = [];
}

public sealed class PlacementQuestion
{
    public string Id { get; set; } = "";
    public string Question { get; set; } = "";
    /// <summary>The subject the question measures; the result is shown subject by subject.</summary>
    public string Topic { get; set; } = "";
    public List<string> Options { get; set; } = [];
    /// <summary>Which line of Options is right: 1 = the first.</summary>
    public int Correct { get; set; }
}

public sealed class FormulaPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<FormulaGroup> Groups { get; set; } = [];
}

public sealed class FormulaGroup
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public List<FormulaItem> Items { get; set; } = [];
}

public sealed class FormulaItem
{
    public string Name { get; set; } = "";
    public string Formula { get; set; } = "";
}

public sealed class NetCalcPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<ExamCalc> Exams { get; set; } = [];
    public string Note { get; set; } = "";
}

public sealed class ExamCalc
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int QuestionCount { get; set; }
    /// <summary>How many wrong answers cancel one right answer (LGS 3, YKS 4).</summary>
    public int WrongPerRight { get; set; } = 4;
}

public sealed class GuidePage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<GuidePlan> Plans { get; set; } = [];
    public List<string> Tips { get; set; } = [];
}

public sealed class GuidePlan
{
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public List<ScheduleRow> Days { get; set; } = [];
}

public sealed class CalendarPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<CalendarRow> Rows { get; set; } = [];
    public string Disclaimer { get; set; } = "";
}

public sealed class CalendarRow
{
    public string Exam { get; set; } = "";
    public string Date { get; set; } = "";
    public string Note { get; set; } = "";
}

public sealed class CampaignPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<Campaign> Items { get; set; } = [];
    public string Note { get; set; } = "";
}

public sealed class Campaign
{
    public string Badge { get; set; } = "";
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
    public string Until { get; set; } = "";
    /// <summary>Discount code for the basket (empty = no code) and its percentage.</summary>
    public string Code { get; set; } = "";
    public int Percent { get; set; }
}

public sealed class BlogPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<BlogPost> Posts { get; set; } = [];
}

public sealed class BlogPost
{
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Date { get; set; } = "";
    public string Category { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<string> Paragraphs { get; set; } = [];
}

public sealed class QuestionPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<QuestionTopic> Topics { get; set; } = [];
}

public sealed class QuestionTopic
{
    public string Title { get; set; } = "";
    public string Level { get; set; } = "";
    public List<QuestionItem> Items { get; set; } = [];
}

public sealed class QuestionItem
{
    public string Question { get; set; } = "";
    public List<string> Options { get; set; } = [];
    public string Answer { get; set; } = "";
    public string Solution { get; set; } = "";
}

public sealed class AboutPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<string> Paragraphs { get; set; } = [];
    public List<CardItem> Values { get; set; } = [];
}

public sealed class FaqPage : IHasPageHead
{
    public PageHead Head { get; set; } = new();
    public List<FaqItem> Items { get; set; } = [];
}
