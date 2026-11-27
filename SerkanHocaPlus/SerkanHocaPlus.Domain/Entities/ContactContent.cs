namespace Contracts;

public sealed class ContactContent
{
    /// <summary>Phone and WhatsApp lines.</summary>
    public List<ContactLine> Lines { get; set; } = [];
    public ContactInfo Info { get; set; } = new();
    public List<SocialLink> Socials { get; set; } = [];
    public string Copyright { get; set; } = "";
}
