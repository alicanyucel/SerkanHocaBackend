namespace Contracts;

/// <summary>A live-chat conversation as the teacher's panel shows it (one visitor's messages, oldest first).</summary>
public sealed class ChatConversation
{
    public string SessionId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime LastAt { get; set; }
    public List<ChatThreadLine> Messages { get; set; } = [];
    /// <summary>The visitor's last message has no reply yet.</summary>
    public bool Waiting => Messages.Count > 0 && string.IsNullOrWhiteSpace(Messages[^1].Reply);
    public int Unanswered => Messages.Count(m => string.IsNullOrWhiteSpace(m.Reply));
}
