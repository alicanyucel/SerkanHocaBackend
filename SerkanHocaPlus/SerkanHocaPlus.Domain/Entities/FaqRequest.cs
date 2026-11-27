namespace Contracts;

/// <summary>The whole question list, in the order to show it.</summary>
public sealed class FaqRequest
{
    public List<FaqItem> Items { get; set; } = [];
}
