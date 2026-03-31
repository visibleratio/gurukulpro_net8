namespace GurukulPro.Domain.Entities;

public class StaffSchedule
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StaffId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public string TimeSlot { get; set; } = string.Empty;
    public string CellType { get; set; } = string.Empty;
    public string CellValue { get; set; } = string.Empty;
    public DateTime? ScheduleDate { get; set; }

    public Staff Staff { get; set; } = null!;
}
