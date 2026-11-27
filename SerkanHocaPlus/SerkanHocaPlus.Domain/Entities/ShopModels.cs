namespace Contracts;

/// <summary>Sign-up form sent to the API.</summary>
public sealed class RegisterRequest
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public bool Consent { get; set; }
}

/// <summary>Login form sent to the API.</summary>
public sealed class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

/// <summary>A member as the API returns it (never the password).</summary>
public sealed class MemberInfo
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
}

/// <summary>The API's answer to sign-up or login.</summary>
public sealed class MemberResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public MemberInfo? Member { get; set; }
    /// <summary>The e-mail address must be confirmed before this member can sign in.</summary>
    public bool NeedsVerification { get; set; }
    /// <summary>With NeedsVerification: what a confirmation link must carry (it changes with the password).</summary>
    public string Stamp { get; set; } = "";
}

/// <summary>Confirming an e-mail address: the link's member and stamp, with the account's password.</summary>
public sealed class VerifyEmailRequest
{
    public int MemberId { get; set; }
    public string Stamp { get; set; } = "";
    public string Password { get; set; } = "";
}

/// <summary>An order request from the checkout page (no card payment: we call the customer).</summary>
public sealed class OrderRequest
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Note { get; set; } = "";
    public List<string> Items { get; set; } = [];
    public string Coupon { get; set; } = "";
    public int? MemberId { get; set; }
    /// <summary>"kart" (PayTR secure payment page) or "havale" (bank transfer / EFT).</summary>
    public string Payment { get; set; } = "havale";
    /// <summary>Billing address as one line (il / ilçe / açık adres).</summary>
    public string Address { get; set; } = "";
    /// <summary>A card order paid in the site's test mode (PaymentMode "Sandbox"): no real money moves.</summary>
    public bool Sandbox { get; set; }
    /// <summary>Who takes the card payment, for the order note: "PayTR", "İyzico", "İyzico test" or "test ödemesi".</summary>
    public string CardProvider { get; set; } = "";
}

/// <summary>The website tells the API how a card payment ended (PayTR's notification, or the test 3D Secure screen).</summary>
public sealed class PaymentResultRequest
{
    public bool Paid { get; set; }
    public decimal Amount { get; set; }
    /// <summary>Paid in test mode: the order becomes "Ödendi".</summary>
    public bool Sandbox { get; set; }
    /// <summary>A short note added to the order (card brand and last 4 digits, instalments, or why it failed). Never the card number.</summary>
    public string Detail { get; set; } = "";
}

/// <summary>A Havale/EFT order still waiting for payment whose customer should get a reminder e-mail now.</summary>
public sealed class ReminderOrder
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    /// <summary>Product titles, comma separated (as stored on the order).</summary>
    public string Products { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedUtc { get; set; }
    /// <summary>1 = first reminder, 2 = last reminder (the day before it's cancelled).</summary>
    public int Stage { get; set; }
}

public sealed class OrderResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public int OrderId { get; set; }
    public decimal Total { get; set; }
}

/// <summary>One line of the basket with its price.</summary>
public sealed class CartLine
{
    public Product Product { get; set; } = new();
    public LessonDetail Detail { get; set; } = new();
    public decimal Amount { get; set; }
}

/// <summary>The basket with totals. Worked out the same way on the website and in the API.</summary>
public sealed class CartSummary
{
    public List<CartLine> Lines { get; set; } = [];
    public decimal Subtotal { get; set; }
    public string Coupon { get; set; } = "";
    public bool CouponValid { get; set; }
    public string CouponTitle { get; set; } = "";
    public int CouponPercent { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
}

/// <summary>The amounts of one order. <c>Discount</c> is the coupon plus the transfer discount; <c>Total</c> is what the customer pays.</summary>
public sealed record OrderTotals(decimal Subtotal, decimal CouponDiscount, decimal TransferDiscount, decimal TransferPercent, decimal Discount, decimal Total);

public static class Pricing
{
    /// <summary>Basket lines and totals for the given lesson codes and discount code.</summary>
    public static CartSummary Compute(SiteContent content, IEnumerable<string> ids, string? coupon)
    {
        var summary = new CartSummary();
        foreach (var id in ids.Distinct())
        {
            var product = content.Products.Items.FirstOrDefault(p => p.Id == id);
            if (product is null) continue;
            var detail = content.Pages.LessonDetails.GetValueOrDefault(id) ?? new LessonDetail();
            summary.Lines.Add(new CartLine { Product = product, Detail = detail, Amount = detail.Amount });
        }
        summary.Subtotal = summary.Lines.Sum(l => l.Amount);

        var code = (coupon ?? "").Trim().ToUpperInvariant();
        if (code.Length > 0)
        {
            summary.Coupon = code;
            var campaign = content.Pages.Campaigns.Items.FirstOrDefault(c => !string.IsNullOrEmpty(c.Code) && c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
            if (campaign is not null && campaign.Percent > 0)
            {
                summary.CouponValid = true;
                summary.CouponTitle = campaign.Title;
                summary.CouponPercent = campaign.Percent;
                summary.Discount = Math.Round(summary.Subtotal * campaign.Percent / 100m, 2);
            }
        }
        summary.Total = summary.Subtotal - summary.Discount;
        return summary;
    }

    /// <summary>
    /// What an order costs: the coupon is already in <paramref name="cart"/>; paying by Havale/EFT (not card) takes the
    /// transfer discount off what is left. The API uses this to price orders, so the amount never comes from the browser.
    /// </summary>
    public static OrderTotals Checkout(CartSummary cart, bool card, decimal transferPercent)
    {
        var percent = card ? 0m : transferPercent;
        var transfer = TransferDiscount(cart.Total, percent);
        return new OrderTotals(cart.Subtotal, cart.Discount, transfer, percent, cart.Discount + transfer, cart.Total - transfer);
    }

    /// <summary>The Havale/EFT discount on a basket total ("TransferDiscountPercent" in appsettings.json; 0 turns it off).</summary>
    public static decimal TransferDiscount(decimal total, decimal percent) =>
        percent <= 0 || total <= 0 ? 0 : Math.Round(total * Math.Min(percent, 50m) / 100m, 2);

    /// <summary>"%3" (Turkish style: the sign before the number).</summary>
    public static string Percent(decimal percent) =>
        "%" + percent.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));

    /// <summary>Turkish money format: 4.800,00 ₺</summary>
    public static string Tl(decimal amount) =>
        amount.ToString("#,##0.00", System.Globalization.CultureInfo.GetCultureInfo("tr-TR")) + " ₺";
}
