using Intermediate.API.Models.Enums;

namespace Intermediate.API.Models.Entities;

public class Report
{
    public int Id { get; set; }
    public ReportReason Reason { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ReporterId { get; set; }
    public User Reporter { get; set; } = null!;

    public int? ListingId { get; set; }
    public Listing? Listing { get; set; }

    public int? ReportedUserId { get; set; }
    public User? ReportedUser { get; set; }
}
