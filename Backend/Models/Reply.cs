namespace Backend.Models;

// One reply inside a ForumThread.
public class Reply
{
    public int Id { get; set; }

    public int ForumThreadId { get; set; }

    public string Content { get; set; } = "";

    // the user who wrote it, which is set from the login and never typed in
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property back to the parent thread.
    public ForumThread? ForumThread { get; set; }
}
