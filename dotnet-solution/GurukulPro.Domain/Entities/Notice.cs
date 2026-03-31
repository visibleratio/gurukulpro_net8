namespace GurukulPro.Domain.Entities;

public class Notice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? SchoolId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public string? AttachmentName { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string Status { get; set; } = "draft";
    public bool IsDraft { get; set; } = true;
    public string DesignatedTo { get; set; } = "all";
    public string DeliveryChannelsJson { get; set; } = "[]";
    public DateTime? ScheduledTime { get; set; }
    public DateTime? SentTime { get; set; }
    public int RecipientCount { get; set; }
    public string ApprovalStatus { get; set; } = "pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
