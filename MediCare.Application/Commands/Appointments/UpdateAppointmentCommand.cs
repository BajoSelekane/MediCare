using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Commands.Appointments;

public class UpdateAppointmentCommand : IRequest<Result<AppointmentDto>>
{
    public UpdateAppointmentRequest Request { get; set; } = null!;
}

public class UpdateAppointmentCommandHandler : IRequestHandler<UpdateAppointmentCommand, Result<AppointmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISmsService _smsService;

    public UpdateAppointmentCommandHandler(IUnitOfWork unitOfWork, ISmsService smsService)
    {
        _unitOfWork = unitOfWork;
        _smsService = smsService;
    }

    public async Task<Result<AppointmentDto>> Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await _unitOfWork.Repository<Appointment>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(a => a.Id == request.Request.Id));

            if (appointment == null)
                return Result<AppointmentDto>.Failure("Appointment not found");

            // Handle time slot change
            if (request.Request.TimeSlotId.HasValue && request.Request.TimeSlotId.Value != appointment.TimeSlotId)
            {
                // Release old time slot
                var oldTimeSlot = await _unitOfWork.Repository<TimeSlot>()
                    .GetAllAsync()
                    .ContinueWith(r => r.Result.FirstOrDefault(ts => ts.Id == appointment.TimeSlotId));

                if (oldTimeSlot != null)
                {
                    oldTimeSlot.BookedAppointments--;
                    oldTimeSlot.UpdateStatus();
                    await _unitOfWork.Repository<TimeSlot>().UpdateAsync(oldTimeSlot);
                }

                // Book new time slot
                var newTimeSlot = await _unitOfWork.Repository<TimeSlot>()
                    .GetAllAsync()
                    .ContinueWith(r => r.Result.FirstOrDefault(ts => ts.Id == request.Request.TimeSlotId.Value));

                if (newTimeSlot == null)
                    return Result<AppointmentDto>.Failure("New time slot not found");

                if (!newTimeSlot.HasAvailableSlots)
                    return Result<AppointmentDto>.Failure("New time slot is fully booked");

                newTimeSlot.BookedAppointments++;
                newTimeSlot.UpdateStatus();
                await _unitOfWork.Repository<TimeSlot>().UpdateAsync(newTimeSlot);

                appointment.TimeSlotId = request.Request.TimeSlotId.Value;
            }

            // Update other properties
            if (request.Request.AppointmentDate.HasValue)
                appointment.AppointmentDate = request.Request.AppointmentDate.Value;

            if (request.Request.Status.HasValue)
                appointment.Status = request.Request.Status.Value;

            if (request.Request.AppointmentDescription != null)
                appointment.AppointmentDescription = request.Request.AppointmentDescription;

            if (request.Request.Notes != null)
                appointment.Notes = request.Request.Notes;

            appointment.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Appointment>().UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            // Send notification if status changed to confirmed
            if (request.Request.Status == Domain.Enums.AppointmentStatus.Confirmed && !appointment.SmsNotificationSent)
            {
                try
                {
                    var patient = await _unitOfWork.Repository<Patient>()
                        .GetAllAsync()
                        .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == appointment.PatientId));

                    var doctor = await _unitOfWork.Repository<Doctor>()
                        .GetAllAsync()
                        .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == appointment.DoctorId));

                    var timeSlot = await _unitOfWork.Repository<TimeSlot>()
                        .GetAllAsync()
                        .ContinueWith(r => r.Result.FirstOrDefault(ts => ts.Id == appointment.TimeSlotId));

                    if (patient != null && doctor != null && timeSlot != null)
                    {
                        await _smsService.SendAppointmentConfirmationAsync(
                            patient.PhoneNumber,
                            patient.PatientName,
                            doctor.DoctorName,
                            appointment.AppointmentDate,
                            timeSlot.StartTime);
                    }
                }
                catch
                {
                    // Log error but don't fail the update
                }
            }

            // Return updated DTO
            var dto = await GetAppointmentDto(appointment);
            return Result<AppointmentDto>.Success(dto, "Appointment updated successfully");
        }
        catch (Exception ex)
        {
            return Result<AppointmentDto>.Failure($"Error updating appointment: {ex.Message}");
        }
    }

    private async Task<AppointmentDto> GetAppointmentDto(Appointment appointment)
    {
        var patient = await _unitOfWork.Repository<Patient>()
            .GetAllAsync()
            .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == appointment.PatientId));

        var doctor = await _unitOfWork.Repository<Doctor>()
            .GetAllAsync()
            .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == appointment.DoctorId));

        var timeSlot = await _unitOfWork.Repository<TimeSlot>()
            .GetAllAsync()
            .ContinueWith(r => r.Result.FirstOrDefault(ts => ts.Id == appointment.TimeSlotId));

        return new AppointmentDto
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
    }
}
