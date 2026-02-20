using MediCare.Application.Common;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Commands.Patients;

public class DeletePatientCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}

public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePatientCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _unitOfWork.Repository<Patient>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == request.Id));

            if (patient == null)
                return Result.Failure("Patient not found");

            // Check if patient has active appointments
            var hasActiveAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => a.PatientId == request.Id && !a.IsDeleted && 
                    (a.Status == Domain.Enums.AppointmentStatus.Pending || 
                     a.Status == Domain.Enums.AppointmentStatus.Confirmed)) > 0;

            if (hasActiveAppointments)
                return Result.Failure("Cannot delete patient with active appointments");

            patient.IsDeleted = true;
            await _unitOfWork.Repository<Patient>().UpdateAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Patient deleted successfully");
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error deleting patient: {ex.Message}");
        }
    }
}
