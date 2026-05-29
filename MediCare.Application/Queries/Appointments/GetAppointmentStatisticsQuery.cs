using MediCore.Application.Common;
using MediCore.Application.Dtos;
using MediCore.Domain.Entities;
using MediCore.Domain.Enums;
using MediCore.Domain.Interfaces;
using MediatR;

namespace MediCore.Application.Queries.Appointments;

public class GetAppointmentStatisticsQuery : IRequest<Result<AppointmentStatisticsDto>>
{
}

public class GetAppointmentStatisticsQueryHandler : IRequestHandler<GetAppointmentStatisticsQuery, Result<AppointmentStatisticsDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAppointmentStatisticsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AppointmentStatisticsDto>> Handle(GetAppointmentStatisticsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var today = DateTime.UtcNow.Date;
            
            var totalAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted);
            
            var todayAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted && a.AppointmentDate.Date == today);
            
            var pendingAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted && a.Status == AppointmentStatus.Pending);
            
            var confirmedAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted && a.Status == AppointmentStatus.Confirmed);
            
            var completedAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted && a.Status == AppointmentStatus.Completed);
            
            var cancelledAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => !a.IsDeleted && a.Status == AppointmentStatus.Cancelled);

            var dto = new AppointmentStatisticsDto
            {
                TotalAppointments = totalAppointments,
                TodayAppointments = todayAppointments,
                PendingAppointments = pendingAppointments,
                ConfirmedAppointments = confirmedAppointments,
                CompletedAppointments = completedAppointments,
                CancelledAppointments = cancelledAppointments
            };

            return Result<AppointmentStatisticsDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<AppointmentStatisticsDto>.Failure($"Error retrieving appointment statistics: {ex.Message}");
        }
    }
}
