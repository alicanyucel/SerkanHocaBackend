using System.Globalization;
using System.Text.RegularExpressions;

namespace Contracts;

// ---- Money received or given back outside the site, written down in the teacher's panel. Nothing is paid from here. ----

/// <summary>How a payment taken in person arrived.</summary>
public static class OfficeMethods
{
    public const string Cash = "Nakit";
    public const string Transfer = "Havale/EFT";
    public static readonly string[] All = [Cash, Transfer];
}

/// <summary>A payment the teacher received personally: it is saved as an approved order.</summary>
public sealed class ManualPayment
{
    public int? MemberId { get; set; }
    /// <summary>Who paid, when it isn't a member.</summary>
    public string Name { get; set; } = "";
    /// <summary>Product.Id: the programme opens for the member and its lessons are added. Empty: something else.</summary>
    public string Program { get; set; } = "";
    /// <summary>What was paid for, when no programme is chosen.</summary>
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Method { get; set; } = "";
    public string Note { get; set; } = "";
}

/// <summary>Money given back for an order.</summary>
public sealed class RefundRequest
{
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Note { get; set; } = "";
    /// <summary>The order becomes "İade Edildi": its programme closes and its unused lessons are taken back.</summary>
    public bool Close { get; set; }
}

public sealed class TeachingRefund
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Note { get; set; } = "";
    /// <summary>This record closed the order.</summary>
    public bool Closed { get; set; }
}

/// <summary>An amount of money as typed: "1500", "1.500", "1.500,50" or "1500.50".</summary>
public static partial class MoneyText
{
    public const decimal Largest = 1_000_000m;

    public static bool TryParse(string? text, out decimal amount)
    {
        var typed = (text ?? "").Replace("₺", "").Replace("TL", "", StringComparison.OrdinalIgnoreCase).Trim();
        // Turkish writing: dots group the thousands, a comma starts the kuruş.
        if (Turkish().IsMatch(typed)) typed = typed.Replace(".", "").Replace(',', '.');
        else if (!Plain().IsMatch(typed)) typed = "";
        return decimal.TryParse(typed, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
    }

    [GeneratedRegex(@"^(\d{1,3}(\.\d{3})+(,\d{1,2})?|\d+,\d{1,2})$")]
    private static partial Regex Turkish();

    [GeneratedRegex(@"^\d+(\.\d{1,2})?$")]
    private static partial Regex Plain();
}
