using MediatR;
using MediCare.Application.Commands.Appointments;
using MediCare.Application.Commands.Doctors;
using MediCare.Application.Commands.Patients;
using MediCare.Application.Commands.TimeSlots;
using MediCare.Application.Dtos;
using MediCare.Application.Queries.Appointments;
using MediCare.Application.Queries.Dashboard;
using MediCare.Application.Queries.Doctors;
using MediCare.Application.Queries.Patients;
using MediCare.Application.Queries.TimeSlots;
using MediCare.Domain.Enums;
using MediCare.Infrastructure.Identity;
using MediCare.Infrastructure.DependencyInjection;
using MediCare.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.EntityFrameworkCore.Design;
//using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration);

// Add MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(
        typeof(CreateAppointmentCommand).Assembly,
        typeof(GetAllAppointmentsQuery).Assembly));

// Add Authentication

//SwaggerGen integrate with JWT Authentication

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MediCare API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter JWT with Bearer into field",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
    {
        new OpenApiSecurityScheme {
            Reference = new OpenApiReference {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        new string[] {}
    }});
});


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "MediCore",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "MediCoreClient",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKey1234567890123456"))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(UserRoles.Admin));
    options.AddPolicy("DoctorOrAdmin", policy => policy.RequireRole(UserRoles.Doctor, UserRoles.Admin));
    options.AddPolicy("ReceptionistOrAdmin", policy => policy.RequireRole(UserRoles.Receptionist, UserRoles.Admin));
    options.AddPolicy("RequireAuthenticated", policy => policy.RequireAuthenticatedUser());
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins(
                builder.Configuration["ClientUrl"] ?? "https://localhost:7205",
                "https://localhost:7205")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Add MudBlazor services


// Add Controllers and API Explorer

builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MediCore API", Version = "v1" });

//    // Add JWT authentication to Swagger
//    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
//        Name = "Authorization",
//        In = ParameterLocation.Header,
//        Type = SecuritySchemeType.ApiKey,
//        Scheme = "Bearer"
//    });

//    c.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            Array.Empty<string>()
//        }
//    });
//});

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<MediCare.Infrastructure.Data.ApplicationDbContext>();
    var userManager = services.GetRequiredService<UserManager<MediCare.Domain.Entities.ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var logger = services.GetRequiredService<ILogger<DbContextSeed>>();

    await DbContextSeed.SeedAsync(context, userManager, roleManager, logger);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowBlazorClient");
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
//app.MapControllers();


// ==================== MINIMAL API ENDPOINTS ====================

// Auth Endpoints
app.MapPost("/api/auth/login", async (LoginRequest request, IIdentityService identityService) =>
{
    var result = await identityService.LoginAsync(request);
    return result.Succeeded ? Results.Ok(result) : Results.Unauthorized();

    
})
    .WithName("Login")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPost("/api/auth/register", async (RegisterRequest request, IIdentityService identityService) =>
{
    var result = await identityService.RegisterAsync(request);
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).AllowAnonymous();

app.MapPost("/api/auth/refresh", async (RefreshTokenRequest request, IIdentityService identityService) =>
{
    var result = await identityService.RefreshTokenAsync(request.Token, request.RefreshToken);
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).AllowAnonymous();

app.MapPost("/api/auth/change-password", [Authorize] async (ChangePasswordRequest request, IIdentityService identityService, HttpContext context) =>
{
    var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (userId == null) return Results.Unauthorized();

    var result = await identityService.ChangePasswordAsync(userId, request);
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
});

app.MapGet("/api/auth/users", [Authorize(Roles = "Admin")] async (IIdentityService identityService) =>
{
    var result = await identityService.GetAllUsersAsync();
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);

})
    .WithName("GetAllUsers")
    .WithOpenApi()
    .AllowAnonymous();


// Dashboard Endpoints
app.MapGet("/api/dashboard/statistics", [Authorize] async (IMediator mediator) =>
{
    var result = await mediator.Send(new GetDashboardStatisticsQuery());
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
})
    .WithName("GetDashboardStatistics")
    .WithOpenApi()
    .AllowAnonymous();


// Patient Endpoints
app.MapGet("/api/patients", [Authorize] async (IMediator mediator, string? searchTerm) =>
{
    var result = await mediator.Send(new GetAllPatientsQuery { SearchTerm = searchTerm });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
})
    .WithName("GetAllPatients")
    .WithOpenApi()
    .AllowAnonymous(); 

app.MapGet("/api/patients/{id:guid}", [Authorize] async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new GetPatientByIdQuery { Id = id });
    return result.Succeeded ? Results.Ok(result) : Results.NotFound(result);
}).WithName("GetPatientById")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPost("/api/Createpatient", [Authorize(Roles = "Admin,Receptionist")] async (CreatePatientRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new CreatePatientCommand { Request = request });
    return result.Succeeded ? Results.Created($"/api/patients/{result.Data?.Id}", result) : Results.BadRequest(result);
}).WithName("CreatePatient")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPut("/api/patients/{id:guid}", [Authorize(Roles = "Admin,Receptionist")] async (Guid id, UpdatePatientRequest request, IMediator mediator) =>
{
    request.Id = id;
    var result = await mediator.Send(new UpdatePatientCommand { Request = request });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("UpdatePatientById")
    .WithOpenApi()
    .AllowAnonymous();

app.MapDelete("/api/patients/{id:guid}", [Authorize(Roles = "Admin")] async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new DeletePatientCommand { Id = id });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("DeletePatientById")
    .WithOpenApi()
    .AllowAnonymous();

// Doctor Endpoints
app.MapGet("/api/doctors", [Authorize] async (IMediator mediator, string? searchTerm, string? specialty, bool? onlyActive) =>
{
    var result = await mediator.Send(new GetAllDoctorsQuery { SearchTerm = searchTerm, Specialty = specialty, OnlyActive = onlyActive });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("GetAllDoctors")
    .WithOpenApi()
    .AllowAnonymous();

app.MapGet("/api/doctors/{id:guid}", [Authorize] async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new GetDoctorByIdQuery { Id = id });
    return result.Succeeded ? Results.Ok(result) : Results.NotFound(result);
}).WithName("GetDoctorById")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPost("/api/doctors", [Authorize(Roles = "Admin")] async (CreateDoctorRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new CreateDoctorCommand { Request = request });
    return result.Succeeded ? Results.Created($"/api/doctors/{result.Data?.Id}", result) : Results.BadRequest(result);
}).WithName("CreateDoctor")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPut("/api/doctors/{id:guid}", [Authorize(Roles = "Admin")] async (Guid id, UpdateDoctorRequest request, IMediator mediator) =>
{
    request.Id = id;
    var result = await mediator.Send(new UpdateDoctorCommand { Request = request });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("UpdateDoctorById")
    .WithOpenApi()
    .AllowAnonymous();

app.MapDelete("/api/doctors/{id:guid}", [Authorize(Roles = "Admin")] async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new DeleteDoctorCommand { Id = id });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("DeleteDoctorById")
    .WithOpenApi()
    .AllowAnonymous();

// TimeSlot Endpoints
app.MapGet("/api/timeslots", [Authorize] async (IMediator mediator, Guid? doctorId, DayOfWeek? dayOfWeek, DateTime? date, bool? onlyAvailable) =>
{
    var filter = new TimeSlotFilterRequest
    {
        DoctorId = doctorId,
        DayOfWeek = dayOfWeek,
        Date = date,
        OnlyAvailable = onlyAvailable
    };
    var result = await mediator.Send(new GetAllTimeSlotsQuery { Filter = filter });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("GetAllTimeSlots")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPost("/api/timeslots", [Authorize(Roles = "Admin,Receptionist")] async (CreateTimeSlotRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new CreateTimeSlotCommand { Request = request });
    return result.Succeeded ? Results.Created($"/api/timeslots/{result.Data?.Id}", result) : Results.BadRequest(result);
}).WithName("CreateTimeSlot")
    .WithOpenApi()
    .AllowAnonymous();

// Appointment Endpoints
app.MapGet("/api/appointments", [Authorize] async (IMediator mediator, DateTime? date, Guid? doctorId, Guid? patientId, MediCare.Domain.Enums.AppointmentStatus? status) =>
{
    var result = await mediator.Send(new GetAllAppointmentsQuery { Date = date, DoctorId = doctorId, PatientId = patientId, Status = status });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("GetAllAppointments")
    .WithOpenApi()
    .AllowAnonymous();

app.MapGet("/api/appointments/statistics", [Authorize] async (IMediator mediator) =>
{
    var result = await mediator.Send(new GetAppointmentStatisticsQuery());
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("GetAppointmentStatistics")
    .WithOpenApi()
    .AllowAnonymous();

app.MapGet("/api/appointments/{id:guid}", [Authorize] async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new GetAppointmentByIdQuery { Id = id });
    return result.Succeeded ? Results.Ok(result) : Results.NotFound(result);
}).WithName("GetAppointmentById")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPost("/api/appointments", [Authorize(Roles = "Admin,Receptionist,Patient")] async (CreateAppointmentRequest request, IMediator mediator) =>
{
    var result = await mediator.Send(new CreateAppointmentCommand { Request = request });
    return result.Succeeded ? Results.Created($"/api/appointments/{result.Data?.Id}", result) : Results.BadRequest(result);
}).WithName("CreateAppointment")
    .WithOpenApi()
    .AllowAnonymous();

app.MapPut("/api/appointments/{id:guid}", [Authorize(Roles = "Admin,Receptionist,Doctor")] async (Guid id, UpdateAppointmentRequest request, IMediator mediator) =>
{
    request.Id = id;
    var result = await mediator.Send(new UpdateAppointmentCommand { Request = request });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("UpdateAppointment")
    .WithOpenApi()
    .AllowAnonymous();

app.MapDelete("/api/appointments/{id:guid}", [Authorize(Roles = "Admin,Receptionist")] async (Guid id, IMediator mediator) =>
{
    var result = await mediator.Send(new DeleteAppointmentCommand { Id = id });
    return result.Succeeded ? Results.Ok(result) : Results.BadRequest(result);
}).WithName("DeleteAppointment")
    .WithOpenApi()
    .AllowAnonymous();

app.Run();
