using MediCare.Domain.Enums;

namespace MediCare.Application.Dtos;

public class TimeSlotDto
{
    public Guid Id { get; set; }
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialty { get; set; } = string.Empty;
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; }
    public int MaxAppointments { get; set; }
    public int BookedAppointments { get; set; }
    public int AvailableSlots => MaxAppointments - BookedAppointments;
    public SlotStatus Status { get; set; }
    public string FormattedTime => $"{DateTime.Today.Add(StartTime):hh:mm tt} - {DateTime.Today.Add(EndTime):hh:mm tt}";
}

public class CreateTimeSlotRequest
{
    public Guid? DoctorId { get; set; }
    public DayOfWeek? DayOfWeek { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public int MaxAppointments { get; set; } = 1;
}

public class TimeSlotFilterRequest
{
    public Guid? DoctorId { get; set; }
    public DayOfWeek? DayOfWeek { get; set; }
    public DateTime? Date { get; set; }
    public bool? OnlyAvailable { get; set; }
}

public class TimeSlotStatisticsDto
{
    public int TotalSlots { get; set; }
    public int AvailableSlots { get; set; }
    public int LimitedSlots { get; set; }
    public int FullyBookedSlots { get; set; }
}
