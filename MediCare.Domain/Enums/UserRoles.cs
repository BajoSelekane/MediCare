namespace MediCore.Domain.Enums;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Doctor = "Doctor";
    public const string Receptionist = "Receptionist";
    public const string Patient = "Patient";
    
    public static readonly string[] AllRoles = { Admin, Doctor, Receptionist, Patient };
}
