namespace Contracts;

/// <summary>An order as the teacher's panel lists it (to approve a Havale/EFT payment that arrived).</summary>
public sealed class TeachingOrder
{
    public int Id { get; set; }
    public int? MemberId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Products { get; set; } = "";
    public decimal Total { get; set; }
    public string Status { get; set; } = "";
    public string Method { get; set; } = "";
    public DateTime Created { get; set; }
    public DateTime? PaidAt { get; set; }
    /// <summary>A payment taken in person and written down in the panel.</summary>
    public bool Manual { get; set; }
    public List<TeachingRefund> Refunds { get; set; } = [];
    public decimal Refunded => Refunds.Sum(r => r.Amount);
    /// <summary>Money was received and not all of it given back yet.</summary>
    public bool CanRefund => Status is "Onaylandı" or "İade Edildi" && Refunded < Total;
    /// <summary>Still waiting: the teacher can approve it (payment arrived) or cancel it.</summary>
    public bool Open => Status is "Ödeme Bekleniyor" or "Havale bekleniyor" or "Ödendi" or "Kart ödemesi bekleniyor";
}
