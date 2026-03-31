namespace GurukulPro.Application.DTOs;

public class NoticeDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public string? AttachmentName { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string Status { get; set; } = "draft";
    public bool IsDraft { get; set; }
    public string DesignatedTo { get; set; } = "all";
    public string[] DeliveryChannels { get; set; } = Array.Empty<string>();
    public DateTime? ScheduledTime { get; set; }
    public DateTime? SentTime { get; set; }
    public int RecipientCount { get; set; }
    public string ApprovalStatus { get; set; } = "pending";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateNoticeDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public string? AttachmentName { get; set; }
    public bool IsDraft { get; set; } = true;
    public string DesignatedTo { get; set; } = "all";
    public string[] DeliveryChannels { get; set; } = Array.Empty<string>();
    public DateTime? ScheduledTime { get; set; }
}
