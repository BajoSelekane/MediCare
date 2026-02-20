namespace MediCare.Application.Dtos;

public class PatientDto
{
    public Guid Id { get; set; }
    public string IDNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? AppointmentDescription { get; set; }
    public int TotalAppointments { get; set; }
}

public class CreatePatientRequest
{
    public string IDNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? AppointmentDescription { get; set; }
}

public class UpdatePatientRequest
{
    public Guid Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? AppointmentDescription { get; set; }
}
