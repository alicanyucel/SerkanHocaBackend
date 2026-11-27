namespace Contracts;

public sealed class PostponeRefusal
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    /// <summary>Who to tell, when the request was refused.</summary>
    public PostponeRequest? Request { get; set; }
}
