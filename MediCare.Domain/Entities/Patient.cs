namespace MediCare.Domain.Entities;

public class Patient : BaseEntity
{
    public string IDNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? AppointmentDescription { get; set; }
    
    // Navigation property
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
