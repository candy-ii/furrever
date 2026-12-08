namespace Backend.Models;

// Maps to the "Thread" model in the SRS (named ForumThread to avoid
// colliding with System.Threading.Thread in C#).
public class ForumThread
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Content { get; set; } = "";

    public string AuthorName { get; set; } = "";

    public string Category { get; set; } = "General";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property — one thread has many replies.
    public ICollection<Reply> Replies { get; set; } = new List<Reply>();
}
