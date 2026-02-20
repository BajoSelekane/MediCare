using MediCore.Application.Common;
using MediCore.Domain.Entities;
using MediCore.Domain.Interfaces;
using MediatR;

namespace MediCore.Application.Commands.Appointments;

public class DeleteAppointmentCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}

public class DeleteAppointmentCommandHandler : IRequestHandler<DeleteAppointmentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISmsService _smsService;

    public DeleteAppointmentCommandHandler(IUnitOfWork unitOfWork, ISmsService smsService)
    {
        _unitOfWork = unitOfWork;
        _smsService = smsService;
    }

    public async Task<Result> Handle(DeleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await _unitOfWork.Repository<Appointment>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(a => a.Id == request.Id));

            if (appointment == null)
                return Result.Failure("Appointment not found");

            // Release time slot
            var timeSlot = await _unitOfWork.Repository<TimeSlot>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(ts => ts.Id == appointment.TimeSlotId));

            if (timeSlot != null)
            {
                timeSlot.BookedAppointments--;
                timeSlot.UpdateStatus();
                await _unitOfWork.Repository<TimeSlot>().UpdateAsync(timeSlot);
            }

            // Send cancellation SMS
            try
            {
                var patient = await _unitOfWork.Repository<Patient>()
                    .GetAllAsync()
                    .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == appointment.PatientId));

                var doctor = await _unitOfWork.Repository<Doctor>()
                    .GetAllAsync()
                    .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == appointment.DoctorId));

                if (patient != null && doctor != null)
                {
                    await _smsService.SendAppointmentCancellationAsync(
                        patient.PhoneNumber,
                        patient.PatientName,
                        doctor.DoctorName,
                        appointment.AppointmentDate);
                }
            }
            catch
            {
                // Log error but don't fail the cancellation
            }

            // Soft delete
            appointment.IsDeleted = true;
            appointment.Status = Domain.Enums.AppointmentStatus.Cancelled;
            await _unitOfWork.Repository<Appointment>().UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Appointment cancelled successfully");
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error cancelling appointment: {ex.Message}");
        }
    }
}
