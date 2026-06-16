using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediCare.Infrastructure.Data;
using MediCare.Infrastructure.Identity;
using MediCare.Infrastructure.Repositories;
using MediCare.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection") ??
                 "Data Source=DESKTOP-84LNG8G\\SQLEXPRESS01;Database=MediCoreDB;TrustServerCertificate=True;Trusted_Connection=True;",
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Identity - use AddIdentityCore and configure IdentityBuilder to avoid relying on AddIdentity extension
        var identityBuilder = services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        });

        // Ensure roles and EF stores are registered
        var builder = new IdentityBuilder(identityBuilder.UserType, typeof(IdentityRole), services);
        builder.AddEntityFrameworkStores<ApplicationDbContext>();
       // builder.AddDefaultTokenProviders();
        builder.AddRoles<IdentityRole>();
        // builder.AddSignInManager();



        // Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<ISmsService, TwilioSmsService>();
        services.AddScoped<IIdentityService, IdentityService>();

        return services;
    }
}
