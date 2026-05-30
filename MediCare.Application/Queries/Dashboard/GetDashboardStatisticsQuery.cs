using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Enums;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Queries.Dashboard;

public class GetDashboardStatisticsQuery : IRequest<Result<DashboardStatisticsDto>>
{
}

public class GetDashboardStatisticsQueryHandler : IRequestHandler<GetDashboardStatisticsQuery, Result<DashboardStatisticsDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDashboardStatisticsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DashboardStatisticsDto>> Handle(GetDashboardStatisticsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var today = DateTime.UtcNow.Date;
            var yesterday = today.AddDays(-1);
            var lastMonth = today.AddMonths(-1);

            // Patient statistics
            var totalPatients = await _unitOfWork.Repository<Patient>().CountAsync(p => !p.IsDeleted);
            var lastMonthPatients = await _unitOfWork.Repository<Patient>()
                .CountAsync(p => !p.IsDeleted && p.CreatedAt < today && p.CreatedAt >= lastMonth);
            var patientsChangePercent = lastMonthPatients > 0 
                ? (int)(((double)(totalPatients - lastMonthPatients) / lastMonthPatients) * 100) 
                : 0;

            // Appointment statistics
            var appointmentsToday = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted && a.AppointmentDate.Date == today);
            var pendingConfirmations = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted && a.Status == AppointmentStatus.Pending);

            // Time slot statistics
            var dayOfWeek = today.DayOfWeek;
            var totalSlots = await _unitOfWork.Repository<TimeSlot>()
                .CountAsync(ts => !ts.IsDeleted && ts.DayOfWeek == dayOfWeek && ts.IsAvailable);
            var availableSlots = await _unitOfWork.Repository<TimeSlot>()
                .CountAsync(ts => !ts.IsDeleted && ts.DayOfWeek == dayOfWeek && ts.IsAvailable && ts.HasAvailableSlots);
            
            var yesterdaySlots = await _unitOfWork.Repository<TimeSlot>()
                .CountAsync(ts => !ts.IsDeleted && ts.DayOfWeek == yesterday.DayOfWeek && ts.IsAvailable && ts.HasAvailableSlots);
            var slotsChangePercent = yesterdaySlots > 0 
                ? (int)(((double)(availableSlots - yesterdaySlots) / yesterdaySlots) * 100) 
                : 0;

            // Doctor statistics
            var doctorsOnDuty = await _unitOfWork.Repository<Doctor>()
                .CountAsync(d => !d.IsDeleted && d.IsActive);
            var doctorsOnLeave = await _unitOfWork.Repository<Doctor>()
                .CountAsync(d => !d.IsDeleted && !d.IsActive);

            // Get today's time slots with details
            var timeSlots = await _unitOfWork.Repository<TimeSlot>().GetAllAsync();
            var doctors = await _unitOfWork.Repository<Doctor>().GetAllAsync();
            
            var todayTimeSlots = timeSlots
                .Where(ts => !ts.IsDeleted && ts.DayOfWeek == dayOfWeek && ts.IsAvailable)
                .Select(ts =>
                {
                    var doctor = doctors.FirstOrDefault(d => d.Id == ts.DoctorId);
                    return new TimeSlotDto
                    {
                        Id = ts.Id,
                        DoctorId = ts.DoctorId,
                        DoctorName = doctor?.DoctorName ?? "Unknown",
                        DoctorSpecialty = doctor?.Specialty ?? "",
                        DayOfWeek = ts.DayOfWeek,
                        StartTime = ts.StartTime,
                        EndTime = ts.EndTime,
                        IsAvailable = ts.IsAvailable,
                        MaxAppointments = ts.MaxAppointments,
                        BookedAppointments = ts.BookedAppointments,
                        Status = ts.Status
                    };
                })
                .OrderBy(ts => ts.StartTime)
                .ToList();

            // Get recent appointments
            var appointments = await _unitOfWork.Repository<Appointment>().GetAllAsync();
            var patients = await _unitOfWork.Repository<Patient>().GetAllAsync();
            
            var recentAppointments = appointments
                .Where(a => !a.IsDeleted)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .Select(a =>
                {
                    var patient = patients.FirstOrDefault(p => p.Id == a.PatientId);
                    var doctor = doctors.FirstOrDefault(d => d.Id == a.DoctorId);
                    return new RecentAppointmentDto
                    {
                        Id = a.Id,
                        PatientName = patient?.PatientName ?? "Unknown",
                        DoctorName = doctor?.DoctorName ?? "Unknown",
                        Department = doctor?.Specialty ?? "",
                        AppointmentDate = a.AppointmentDate,
                        Status = a.Status.ToString()
                    };
                })
                .ToList();

            var dto = new DashboardStatisticsDto
            {
                TotalPatients = totalPatients,
                PatientsChangePercent = patientsChangePercent,
                AppointmentsToday = appointmentsToday,
                PendingConfirmations = pendingConfirmations,
                AvailableSlots = availableSlots,
                SlotsChangePercent = slotsChangePercent,
                DoctorsOnDuty = doctorsOnDuty,
                DoctorsOnLeave = doctorsOnLeave,
                TodayTimeSlots = todayTimeSlots,
                RecentAppointments = recentAppointments
            };

            return Result<DashboardStatisticsDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<DashboardStatisticsDto>.Failure($"Error retrieving dashboard statistics: {ex.Message}");
        }
    }
}
