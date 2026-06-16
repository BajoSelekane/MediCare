using MediCare.Domain.Entities;
using MediCare.Domain.Enums;
using MediCare.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MediCare.Infrastructure.Persistence;

public class DbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<DbContextSeed> logger)
    {
        try
        {
            await context.Database.MigrateAsync();

            // Seed roles
            await SeedRolesAsync(roleManager);

            // Seed admin user
            await SeedAdminUserAsync(userManager);

            // Seed doctors
            await SeedDoctorsAsync(context);

            // Seed patients
            await SeedPatientsAsync(context);

            // Seed time slots
            await SeedTimeSlotsAsync(context);

            logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding database");
            throw;
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in UserRoles.AllRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
    {
        var adminEmail = "admin@medicore.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                FirstName = "System",
                LastName = "Administrator",
                Email = adminEmail,
                UserName = adminEmail,
                PhoneNumber = "+1234567890",
                DateOfBirth = new DateTime(1990, 1, 1),
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, UserRoles.Admin);
            }
        }

        // Seed receptionist user
        var receptionistEmail = "receptionist@medicore.com";
        var receptionistUser = await userManager.FindByEmailAsync(receptionistEmail);

        if (receptionistUser == null)
        {
            receptionistUser = new ApplicationUser
            {
                FirstName = "Sarah",
                LastName = "Johnson",
                Email = receptionistEmail,
                UserName = receptionistEmail,
                PhoneNumber = "+1234567891",
                DateOfBirth = new DateTime(1992, 5, 15),
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            var result = await userManager.CreateAsync(receptionistUser, "Reception@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(receptionistUser, UserRoles.Receptionist);
            }
        }
    }

    private static async Task SeedDoctorsAsync(ApplicationDbContext context)
    {
        if (await context.Doctors.AnyAsync())
            return;

        var doctors = new List<Doctor>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                DoctorName = "Dr. Sarah Mitchell",
                Specialty = "Cardiology",
                Email = "sarah.mitchell@medicore.com",
                PhoneNumber = "+1234567892",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                DoctorName = "Dr. James Wilson",
                Specialty = "Neurology",
                Email = "james.wilson@medicore.com",
                PhoneNumber = "+1234567893",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                DoctorName = "Dr. Emily Chen",
                Specialty = "Pediatrics",
                Email = "emily.chen@medicore.com",
                PhoneNumber = "+1234567894",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                DoctorName = "Dr. Robert Clark",
                Specialty = "Orthopedics",
                Email = "robert.clark@medicore.com",
                PhoneNumber = "+1234567895",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                DoctorName = "Dr. Lisa Anderson",
                Specialty = "Dermatology",
                Email = "lisa.anderson@medicore.com",
                PhoneNumber = "+1234567896",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                DoctorName = "Dr. Michael Torres",
                Specialty = "General Medicine",
                Email = "michael.torres@medicore.com",
                PhoneNumber = "+1234567897",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Doctors.AddRangeAsync(doctors);
        await context.SaveChangesAsync();
    }

    private static async Task SeedPatientsAsync(ApplicationDbContext context)
    {
        if (await context.Patients.AnyAsync())
            return;

        var patients = new List<Patient>
        {
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IDNumber = "ID001234",
                PatientName = "John Smith",
                Email = "john.smith@email.com",
                PhoneNumber = "+1234567898",
                DateOfBirth = new DateTime(1985, 3, 15),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                IDNumber = "ID001235",
                PatientName = "Mary Johnson",
                Email = "mary.johnson@email.com",
                PhoneNumber = "+1234567899",
                DateOfBirth = new DateTime(1990, 7, 22),
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                IDNumber = "ID001236",
                PatientName = "David Brown",
                Email = "david.brown@email.com",
                PhoneNumber = "+1234567900",
                DateOfBirth = new DateTime(1978, 11, 8),
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Patients.AddRangeAsync(patients);
        await context.SaveChangesAsync();
    }

    private static async Task SeedTimeSlotsAsync(ApplicationDbContext context)
    {
        if (await context.TimeSlots.AnyAsync())
            return;

        var doctors = await context.Doctors.ToListAsync();
        var timeSlots = new List<TimeSlot>();

        foreach (var doctor in doctors)
        {
            // Create time slots for each weekday
            for (int day = 1; day <= 5; day++) // Monday to Friday
            {
                var dayOfWeek = (DayOfWeek)day;
                
                // Morning slots
                timeSlots.Add(new TimeSlot
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = dayOfWeek,
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(9),
                    MaxAppointments = 4,
                    IsAvailable = true,
                    Status = SlotStatus.Available
                });

                timeSlots.Add(new TimeSlot
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = dayOfWeek,
                    StartTime = TimeSpan.FromHours(9),
                    EndTime = TimeSpan.FromHours(10),
                    MaxAppointments = 4,
                    IsAvailable = true,
                    Status = SlotStatus.Available
                });

                timeSlots.Add(new TimeSlot
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = dayOfWeek,
                    StartTime = TimeSpan.FromHours(10),
                    EndTime = TimeSpan.FromHours(11),
                    MaxAppointments = 4,
                    IsAvailable = true,
                    Status = SlotStatus.Available
                });

                // Afternoon slots
                timeSlots.Add(new TimeSlot
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = dayOfWeek,
                    StartTime = TimeSpan.FromHours(13),
                    EndTime = TimeSpan.FromHours(14),
                    MaxAppointments = 4,
                    IsAvailable = true,
                    Status = SlotStatus.Available
                });

                timeSlots.Add(new TimeSlot
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = dayOfWeek,
                    StartTime = TimeSpan.FromHours(14),
                    EndTime = TimeSpan.FromHours(15),
                    MaxAppointments = 4,
                    IsAvailable = true,
                    Status = SlotStatus.Available
                });

                timeSlots.Add(new TimeSlot
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = dayOfWeek,
                    StartTime = TimeSpan.FromHours(15),
                    EndTime = TimeSpan.FromHours(16),
                    MaxAppointments = 4,
                    IsAvailable = true,
                    Status = SlotStatus.Available
                });
            }
        }

        await context.TimeSlots.AddRangeAsync(timeSlots);
        await context.SaveChangesAsync();
    }
}
