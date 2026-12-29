namespace Backend.Models;

// One row in the "BlogReactions" table. Tracks a user's reaction to a blog post.
public class BlogReaction
{
    public int Id { get; set; }

    /// <summary>FK to the blog post being reacted to.</summary>
    public int BlogPostId { get; set; }

    // a random id that the browser makes up and remembers, since guests can react too
    public string UserId { get; set; } = "";

    /// <summary>"like" or "heart" — kept as a string for flexibility.</summary>
    public string ReactionType { get; set; } = "like";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property back to the post.
    public BlogPost? BlogPost { get; set; }
}
