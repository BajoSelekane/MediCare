using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Enums;
using MediCare.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Application.Commands.Appointments;

public class CreateAppointmentCommand : IRequest<Result<AppointmentDto>>
{
    public CreateAppointmentRequest Request { get; set; } = null!;
}

public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, Result<AppointmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISmsService _smsService;

    public CreateAppointmentCommandHandler(IUnitOfWork unitOfWork, ISmsService smsService)
    {
        _unitOfWork = unitOfWork;
        _smsService = smsService;
    }

    public async Task<Result<AppointmentDto>> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate time slot
            var timeSlot = await _unitOfWork.Repository<TimeSlot>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(ts => ts.Id == request.Request.TimeSlotId));

            if (timeSlot == null)
                return Result<AppointmentDto>.Failure("Time slot not found");

            if (!timeSlot.HasAvailableSlots)
                return Result<AppointmentDto>.Failure("Time slot is fully booked");

            // Validate patient
            var patient = await _unitOfWork.Repository<Patient>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == request.Request.PatientId));

            if (patient == null)
                return Result<AppointmentDto>.Failure("Patient not found");

            // Validate doctor
            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == request.Request.DoctorId));

            if (doctor == null)
                return Result<AppointmentDto>.Failure("Doctor not found");

            // Create appointment
            var appointment = new Appointment
            {
                PatientId = request.Request.PatientId,
                DoctorId = request.Request.DoctorId,
                TimeSlotId = request.Request.TimeSlotId,
                PhoneNumber = request.Request.PhoneNumber,
                AppointmentDate = request.Request.AppointmentDate,
                EndTime = request.Request.AppointmentDate.Add(timeSlot.EndTime - timeSlot.StartTime),
                AppointmentDescription = request.Request.AppointmentDescription,
                Notes = request.Request.Notes,
                Status = AppointmentStatus.Pending
            };

            await _unitOfWork.Repository<Appointment>().AddAsync(appointment);

            // Update time slot
            timeSlot.BookedAppointments++;
            timeSlot.UpdateStatus();
            await _unitOfWork.Repository<TimeSlot>().UpdateAsync(timeSlot);

            await _unitOfWork.SaveChangesAsync();

            // Send SMS notification
            try
            {
                var smsSent = await _smsService.SendAppointmentConfirmationAsync(
                    patient.PhoneNumber,
                    patient.PatientName,
                    doctor.DoctorName,
                    appointment.AppointmentDate,
                    timeSlot.StartTime);

                if (smsSent)
                {
                    appointment.SmsNotificationSent = true;
                    appointment.SmsSentAt = DateTime.UtcNow;
                    await _unitOfWork.Repository<Appointment>().UpdateAsync(appointment);
                    await _unitOfWork.SaveChangesAsync();
                }
            }
            catch
            {
                Console.WriteLine("Failed to send SMS notification for appointment ID: " + appointment.Id + patient.PhoneNumber);
                //Log SMS error but don't fail the appointment creation
            }

            // Return DTO
            var dto = new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = patient.PatientName,
                PatientPhoneNumber = patient.PhoneNumber,
                DoctorId = appointment.DoctorId,
                DoctorName = doctor.DoctorName,
                DoctorSpecialty = doctor.Specialty,
                TimeSlotId = appointment.TimeSlotId,
                PhoneNumber = appointment.PhoneNumber,
                AppointmentDate = appointment.AppointmentDate,
                StartTime = timeSlot.StartTime,
                EndTime = appointment.EndTime,
                AppointmentDescription = appointment.AppointmentDescription,
                Status = appointment.Status,
                Notes = appointment.Notes,
                SmsNotificationSent = appointment.SmsNotificationSent,
                CreatedAt = appointment.CreatedAt
            };

            return Result<AppointmentDto>.Success(dto, "Appointment created successfully");
        }
        catch (Exception ex)
        {
            return Result<AppointmentDto>.Failure($"Error creating appointment: {ex.Message}");
        }
    }
}
