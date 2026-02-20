using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Commands.Patients;

public class UpdatePatientCommand : IRequest<Result<PatientDto>>
{
    public UpdatePatientRequest Request { get; set; } = null!;
}

public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, Result<PatientDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePatientCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PatientDto>> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _unitOfWork.Repository<Patient>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == request.Request.Id));

            if (patient == null)
                return Result<PatientDto>.Failure("Patient not found");

            patient.PatientName = request.Request.PatientName;
            patient.Email = request.Request.Email;
            patient.PhoneNumber = request.Request.PhoneNumber;
            patient.DateOfBirth = request.Request.DateOfBirth;
            patient.AppointmentDescription = request.Request.AppointmentDescription;
            patient.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Patient>().UpdateAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            var totalAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => a.PatientId == patient.Id && !a.IsDeleted);

            var dto = new PatientDto
            {
                Id = patient.Id,
                IDNumber = patient.IDNumber,
                PatientName = patient.PatientName,
                Email = patient.Email,
                PhoneNumber = patient.PhoneNumber,
                DateOfBirth = patient.DateOfBirth,
                AppointmentDescription = patient.AppointmentDescription,
                TotalAppointments = totalAppointments
            };

            return Result<PatientDto>.Success(dto, "Patient updated successfully");
        }
        catch (Exception ex)
        {
            return Result<PatientDto>.Failure($"Error updating patient: {ex.Message}");
        }
    }
}
