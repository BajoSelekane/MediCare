namespace MediCore.Application.Dtos;

public class DashboardStatisticsDto
{
    public int TotalPatients { get; set; }
    public int PatientsChangePercent { get; set; }
    public int AppointmentsToday { get; set; }
    public int PendingConfirmations { get; set; }
    public int AvailableSlots { get; set; }
    public int SlotsChangePercent { get; set; }
    public int DoctorsOnDuty { get; set; }
    public int DoctorsOnLeave { get; set; }
    public List<TimeSlotDto> TodayTimeSlots { get; set; } = new();
    public List<RecentAppointmentDto> RecentAppointments { get; set; } = new();
}

public class RecentAppointmentDto
{
    public Guid Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
