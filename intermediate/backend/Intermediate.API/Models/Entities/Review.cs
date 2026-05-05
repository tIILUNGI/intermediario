namespace Intermediate.API.Models.Entities;

public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ReviewerId { get; set; }
    public User Reviewer { get; set; } = null!;

    public int ReviewedId { get; set; }
    public User Reviewed { get; set; } = null!;
}
