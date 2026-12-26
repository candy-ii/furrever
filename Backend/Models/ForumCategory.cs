namespace Backend.Models;

// One forum category managed by Admins (FR19).
public class ForumCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Description { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
