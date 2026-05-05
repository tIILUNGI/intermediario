using Intermediate.API.Models.Enums;

namespace Intermediate.API.Models.Entities;

public class Visit
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public VisitStatus Status { get; set; } = VisitStatus.Pending;
    public string Notes { get; set; } = string.Empty;

    public int VisitorId { get; set; }
    public User Visitor { get; set; } = null!;

    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;
}
