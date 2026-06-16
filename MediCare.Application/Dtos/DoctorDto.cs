namespace MediCare.Application.Dtos;

public class DoctorDto
{
    public Guid Id { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int TotalAppointments { get; set; }
    public int TodayAppointments { get; set; }
}

public class CreateDoctorRequest
{
    public string DoctorName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ImageUrl { get; set; }
}

public class UpdateDoctorRequest
{
    public Guid Id { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
}
