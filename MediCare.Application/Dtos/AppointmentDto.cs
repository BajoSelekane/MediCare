using MediCare.Domain.Enums;

namespace MediCare.Application.Dtos;

public class AppointmentDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientPhoneNumber { get; set; } = string.Empty;
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialty { get; set; } = string.Empty;
    public Guid TimeSlotId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? AppointmentDescription { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Notes { get; set; }
    public bool SmsNotificationSent { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAppointmentRequest
{
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public Guid TimeSlotId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public string? AppointmentDescription { get; set; }
    public string? Notes { get; set; }
}

public class UpdateAppointmentRequest
{
    public Guid Id { get; set; }
    public Guid? TimeSlotId { get; set; }
    public DateTime? AppointmentDate { get; set; }
    public string? AppointmentDescription { get; set; }
    public AppointmentStatus? Status { get; set; }
    public string? Notes { get; set; }
}

public class AppointmentStatisticsDto
{
    public int TotalAppointments { get; set; }
    public int TodayAppointments { get; set; }
    public int PendingAppointments { get; set; }
    public int ConfirmedAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public int CancelledAppointments { get; set; }
}
