using Microsoft.AspNetCore.Identity;

namespace MediCare.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public DateTime DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;
    
    // For doctors - link to Doctor entity
    public Guid? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    
    // For patients - link to Patient entity
    public Guid? PatientId { get; set; }
    public Patient? Patient { get; set; }
    // Ensure non-null default values so existing seeds/inserts don't fail
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiryTime { get; set; } = DateTime.MinValue;
}
