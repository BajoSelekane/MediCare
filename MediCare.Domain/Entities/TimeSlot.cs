using MediCare.Domain.Enums;

namespace MediCare.Domain.Entities;

public class TimeSlot : BaseEntity
{
    public Guid DoctorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; } 
    public TimeSpan EndTime { get; set; } 
    public bool IsAvailable { get; set; } = true;
    public int MaxAppointments { get; set; } = 1;
    public int BookedAppointments { get; set; } = 0;
    public SlotStatus Status { get; set; } = SlotStatus.Available;
    
    // Navigation properties
    public Doctor Doctor { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    
    public bool HasAvailableSlots => BookedAppointments < MaxAppointments;
    
    public void UpdateStatus()
    {
        if (BookedAppointments >= MaxAppointments)
            Status = SlotStatus.FullyBooked;
        else if (BookedAppointments >= MaxAppointments * 0.8)
            Status = SlotStatus.Limited;
        else
            Status = SlotStatus.Available;
    }
}
