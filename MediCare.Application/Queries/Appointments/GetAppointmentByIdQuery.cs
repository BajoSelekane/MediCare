using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Queries.Appointments;

public class GetAppointmentByIdQuery : IRequest<Result<AppointmentDto>>
{
    public Guid Id { get; set; }
}

public class GetAppointmentByIdQueryHandler : IRequestHandler<GetAppointmentByIdQuery, Result<AppointmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAppointmentByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AppointmentDto>> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await _unitOfWork.Repository<Appointment>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(a => a.Id == request.Id && !a.IsDeleted));

            if (appointment == null)
                return Result<AppointmentDto>.Failure("Appointment not found");

            var patient = await _unitOfWork.Repository<Patient>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == appointment.PatientId));

            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == appointment.DoctorId));

            var timeSlot = await _unitOfWork.Repository<TimeSlot>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(ts => ts.Id == appointment.TimeSlotId));

            var dto = new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = patient?.PatientName ?? "Unknown",
                PatientPhoneNumber = patient?.PhoneNumber ?? "",
                DoctorId = appointment.DoctorId,
                DoctorName = doctor?.DoctorName ?? "Unknown",
                DoctorSpecialty = doctor?.Specialty ?? "",
                TimeSlotId = appointment.TimeSlotId,
                PhoneNumber = appointment.PhoneNumber,
                AppointmentDate = appointment.AppointmentDate,
                StartTime = timeSlot?.StartTime ?? TimeSpan.Zero,
                EndTime = appointment.EndTime,
                AppointmentDescription = appointment.AppointmentDescription,
                Status = appointment.Status,
                Notes = appointment.Notes,
                SmsNotificationSent = appointment.SmsNotificationSent,
                CreatedAt = appointment.CreatedAt
            };

            return Result<AppointmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<AppointmentDto>.Failure($"Error retrieving appointment: {ex.Message}");
        }
    }
}
