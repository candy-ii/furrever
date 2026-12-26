namespace Backend.Models;

// one message in a conversation
public class Message
{
    public int Id { get; set; }

    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    public int SenderId { get; set; } // one of the two users in the conversation, which is set from the login
    public string Text { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } // whether the other user has opened the conversation since
}
