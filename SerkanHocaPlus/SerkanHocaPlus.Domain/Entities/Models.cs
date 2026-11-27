namespace Contracts;

/// <summary>Everything the website shows. The API serves it; the website reads it.</summary>
public sealed class SiteContent
{
    public BrandInfo Brand { get; set; } = new();
    public List<NavItem> Menu { get; set; } = [];
    public LabelsInfo Labels { get; set; } = new();
    public HeroInfo Hero { get; set; } = new();
    public StatsInfo Stats { get; set; } = new();
    public ProductsInfo Products { get; set; } = new();
    public ReviewsInfo Reviews { get; set; } = new();
    public PartnersInfo Partners { get; set; } = new();
    public PlatformInfo Platform { get; set; } = new();
    public CallbackInfo Callback { get; set; } = new();
    public List<ContactLine> Contact { get; set; } = [];
    public ContactInfo ContactInfo { get; set; } = new();
    public FooterInfo Footer { get; set; } = new();
    public string ChatText { get; set; } = "";
    /// <summary>Inner pages (lessons list and details, tools, blog...).</summary>
    public PagesInfo Pages { get; set; } = new();
}

public sealed class BrandInfo
{
    public string Name { get; set; } = "";
    public string Mark { get; set; } = "";
    public string Domain { get; set; } = "";
}

public sealed class NavItem
{
    public string Title { get; set; } = "";
    public string Href { get; set; } = "#";
    /// <summary>Second line shown in the tools menu.</summary>
    public string Subtitle { get; set; } = "";
    public string Icon { get; set; } = "";
    /// <summary>Tools menu block (0 = top block on white, 1 = lower block on grey).</summary>
    public int Group { get; set; }
    public List<NavItem> Children { get; set; } = [];
}

/// <summary>Words on the header buttons and the basket.</summary>
public sealed class LabelsInfo
{
    public string Login { get; set; } = "";
    public string Basket { get; set; } = "";
    public string BasketEmpty { get; set; } = "";
    public string BasketEmptyText { get; set; } = "";
    public string BasketLink { get; set; } = "";
    public string AddToBasket { get; set; } = "";
    public string AddedToBasket { get; set; } = "";
    public string Details { get; set; } = "";
    public string Badge { get; set; } = "";
}

public sealed class HeroInfo
{
    /// <summary>The small line above the title. (The initial values here also fill databases made before these fields existed.)</summary>
    public string Kicker { get; set; } = "Temel Eğitim ve Başlangıç Seviyesi Takviye";
    /// <summary>The topic names that scroll under the opening section.</summary>
    public List<string> Topics { get; set; } =
    [
        "Dört İşlem", "Kesirler", "Rasyonel Sayılar", "Üslü Sayılar", "Köklü Sayılar", "Oran-Orantı", "Denklemler",
        "Problemler", "Açılar", "Üçgenler", "Çokgenler", "Fonksiyonlar", "Polinomlar", "2. Dereceden Denklemler",
    ];
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public string Description { get; set; } = "";
    public string ButtonText { get; set; } = "";
    public string ButtonHref { get; set; } = "#";
    /// <summary>Second, lighter button next to the main one.</summary>
    public string SecondaryText { get; set; } = "";
    public string SecondaryHref { get; set; } = "#";
    /// <summary>The "learning journey" card on the right of the hero.</summary>
    public string JourneyTitle { get; set; } = "";
    public List<StepItem> Journey { get; set; } = [];
    public string JourneyNote { get; set; } = "";
    /// <summary>Old field (sticky note text); no longer shown.</summary>
    public string Note { get; set; } = "";
}

public sealed class StatsInfo
{
    public string Kicker { get; set; } = "";
    public string TitleLine1 { get; set; } = "";
    public string TitleLine2 { get; set; } = "";
    public List<Highlight> Highlights { get; set; } = [];
    public List<Counter> Counters { get; set; } = [];
}

public sealed class Highlight
{
    public string Icon { get; set; } = "";
    public string Value { get; set; } = "";
    public string Label { get; set; } = "";
    public string Text { get; set; } = "";
}

public sealed class Counter
{
    public string Icon { get; set; } = "";
    public string Value { get; set; } = "";
    public string Label { get; set; } = "";
}

public sealed class ProductsInfo
{
    public string TitleHighlight { get; set; } = "";
    public string TitleRest { get; set; } = "";
    public string Description { get; set; } = "";
    public List<Product> Items { get; set; } = [];
}

public sealed class Product
{
    public string Id { get; set; } = "";
    public string Term { get; set; } = "";
    public string Title { get; set; } = "";
    /// <summary>The three facts under the title (icon: cal-start, cal-end, stopwatch...).</summary>
    public List<ProductMeta> Meta { get; set; } = [];
    public string Description { get; set; } = "";
    public string Href { get; set; } = "#";
    public ProductCover Cover { get; set; } = new();
}

public sealed class ProductMeta
{
    public string Icon { get; set; } = "";
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
}

public sealed class ProductCover
{
    public string Tag { get; set; } = "";
    public string Title { get; set; } = "";
    public string Quote { get; set; } = "";
    public string Slogan { get; set; } = "";
    public string Year { get; set; } = "";
    public string Season { get; set; } = "";
    /// <summary>Main colour of the cover (hex).</summary>
    public string Color { get; set; } = "#5b16c9";
}

public sealed class ReviewsInfo
{
    public string TitleLine1 { get; set; } = "";
    public string TitleLine2 { get; set; } = "";
    public string Description { get; set; } = "";
    public List<Review> Items { get; set; } = [];
}

/// <summary>Who wrote a review.</summary>
public static class ReviewRoles
{
    public const string Student = "Öğrenci";
    public const string Parent = "Veli";

    public static IReadOnlyList<string> All { get; } = [Student, Parent];
}

public sealed class Review
{
    public string Name { get; set; } = "";
    /// <summary>See <see cref="ReviewRoles"/>; empty when not stated.</summary>
    public string Role { get; set; } = "";
    public string City { get; set; } = "";
    public string Date { get; set; } = "";
    public string Text { get; set; } = "";
}

public sealed class PartnersInfo
{
    public string TitleStart { get; set; } = "";
    public string TitleHighlight { get; set; } = "";
    public string Description { get; set; } = "";
    public List<Partner> Items { get; set; } = [];
    public List<Feature> Features { get; set; } = [];
}

public sealed class Partner
{
    /// <summary>Card title (e.g. "Fen Lisesi").</summary>
    public string Name { get; set; } = "";
    /// <summary>Small tag under the title (e.g. "LGS").</summary>
    public string Initials { get; set; } = "";
    /// <summary>Icon: atom, cap, compass, medical, book or chart.</summary>
    public string Shape { get; set; } = "cap";
}

public sealed class Feature
{
    public string Icon { get; set; } = "";
    public string Highlight { get; set; } = "";
    public string Rest { get; set; } = "";
}

public sealed class PlatformInfo
{
    public string TitleHighlight { get; set; } = "";
    public string TitleRest { get; set; } = "";
    public string Description { get; set; } = "";
    public string ButtonText { get; set; } = "";
    public string ButtonHref { get; set; } = "#";
}

public sealed class CallbackInfo
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
}

/// <summary>A call-back request sent by the form.</summary>
public sealed class CallbackRequest
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    /// <summary>What the level assessment form asked for.</summary>
    public string Details { get; set; } = "";
}

/// <summary>A message sent from the chat box.</summary>
public sealed class ChatRequest
{
    public string Name { get; set; } = "";
    public string Message { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    /// <summary>The visitor's conversation (a random id kept in their browser), so earlier messages and replies show.</summary>
    public string SessionId { get; set; } = "";
}

/// <summary>One message of a chat conversation with the team's reply, if there is one yet.</summary>
public sealed class ChatLine
{
    public string Text { get; set; } = "";
    public DateTime SentAt { get; set; }
    public string Reply { get; set; } = "";
    public DateTime? RepliedAt { get; set; }
}

/// <summary>The API's answer to a form.</summary>
public sealed record ApiMessage(string Message);

public sealed class ContactLine
{
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
    public string Href { get; set; } = "#";
    public string Icon { get; set; } = "";
}

/// <summary>Shown on the contact page; empty values are left out.</summary>
public sealed class ContactInfo
{
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
}

public sealed class FooterInfo
{
    public List<NavItem> TopLinks { get; set; } = [];
    public List<FooterColumn> Columns { get; set; } = [];
    public List<SocialLink> Socials { get; set; } = [];
    public List<NavItem> LegalLinks { get; set; } = [];
    public string Copyright { get; set; } = "";
    public List<string> Payments { get; set; } = [];
}

public sealed class FooterColumn
{
    public string Title { get; set; } = "";
    public List<NavItem> Links { get; set; } = [];
}

public sealed class SocialLink
{
    public string Network { get; set; } = "";
    public string Href { get; set; } = "#";
}
