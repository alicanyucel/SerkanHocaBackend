namespace Contracts;

/// <summary>The top menu and the link lists in the footer.</summary>
public sealed class NavigationContent
{
    public List<NavItem> Menu { get; set; } = [];
    public List<FooterColumn> Columns { get; set; } = [];
    public List<NavItem> FooterLinks { get; set; } = [];
}
