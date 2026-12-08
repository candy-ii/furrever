namespace Backend.Models;

// One reply inside a ForumThread.
public class Reply
{
    public int Id { get; set; }

    public int ForumThreadId { get; set; }

    public string Content { get; set; } = "";

    public string AuthorName { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property back to the parent thread.
    public ForumThread? ForumThread { get; set; }
}
