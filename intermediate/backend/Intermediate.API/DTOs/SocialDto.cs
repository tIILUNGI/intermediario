using Intermediate.API.Models.Enums;

namespace Intermediate.API.DTOs;

public class MessageDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool IsRead { get; set; }
    public int SenderId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public int ReceiverId { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public int? ListingId { get; set; }
}

public class MessageCreateDto
{
    public string Content { get; set; } = string.Empty;
    public int ReceiverId { get; set; }
    public int? ListingId { get; set; }
}

public class VisitDto
{
    public int Id { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int VisitorId { get; set; }
    public string VisitorName { get; set; } = string.Empty;
    public int ListingId { get; set; }
    public string ListingTitle { get; set; } = string.Empty;
}

public class VisitCreateDto
{
    public DateTime ScheduledAt { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int ListingId { get; set; }
}
