namespace Contracts;

public sealed class ChatThreadLine
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public DateTime SentAt { get; set; }
    public string Reply { get; set; } = "";
    public DateTime? RepliedAt { get; set; }
}
