namespace Contracts;

// ---- A student asks to postpone one lesson ----

public static class PostponeStatus
{
    public const string Waiting = "Bekliyor";
    public const string Approved = "Onaylandı";
    public const string Refused = "Reddedildi";
    /// <summary>The teacher cancelled the whole lesson before answering.</summary>
    public const string Closed = "Kapandı";
}
