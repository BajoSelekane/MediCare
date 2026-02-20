using MediCare.Application.Common;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Commands.Doctors;

public class DeleteDoctorCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}

public class DeleteDoctorCommandHandler : IRequestHandler<DeleteDoctorCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDoctorCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteDoctorCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == request.Id));

            if (doctor == null)
                return Result.Failure("Doctor not found");

            // Check if doctor has active appointments
            var hasActiveAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => a.DoctorId == request.Id && !a.IsDeleted && 
                    (a.Status == Domain.Enums.AppointmentStatus.Pending || 
                     a.Status == Domain.Enums.AppointmentStatus.Confirmed)) > 0;

            if (hasActiveAppointments)
                return Result.Failure("Cannot delete doctor with active appointments");

            doctor.IsDeleted = true;
            doctor.IsActive = false;
            await _unitOfWork.Repository<Doctor>().UpdateAsync(doctor);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Doctor deleted successfully");
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error deleting doctor: {ex.Message}");
        }
    }
}
