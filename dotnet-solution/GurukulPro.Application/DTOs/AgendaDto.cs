namespace GurukulPro.Application.DTOs;

public class AgendaEventDto
{
    public Guid Id { get; set; }
    public Guid? SchoolId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string MeetingType { get; set; } = "meeting";
    public DateTime EventDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public string[] Participants { get; set; } = Array.Empty<string>();
    public int? ReminderMinutes { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateAgendaEventDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string MeetingType { get; set; } = "meeting";
    public DateTime EventDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public string[] Participants { get; set; } = Array.Empty<string>();
    public int? ReminderMinutes { get; set; }
}
