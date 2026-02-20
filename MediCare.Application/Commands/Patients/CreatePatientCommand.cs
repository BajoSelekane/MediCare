using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Commands.Patients;

public class CreatePatientCommand : IRequest<Result<PatientDto>>
{
    public CreatePatientRequest Request { get; set; } = null!;
}

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Result<PatientDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreatePatientCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PatientDto>> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Check if patient with same ID number exists
            var existingPatient = await _unitOfWork.Repository<Patient>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(p => p.IDNumber == request.Request.IDNumber));

            if (existingPatient != null)
                return Result<PatientDto>.Failure("Patient with this ID number already exists");

            var patient = new Patient
            {
                IDNumber = request.Request.IDNumber,
                PatientName = request.Request.PatientName,
                Email = request.Request.Email,
                PhoneNumber = request.Request.PhoneNumber,
                DateOfBirth = request.Request.DateOfBirth,
                AppointmentDescription = request.Request.AppointmentDescription
            };

            await _unitOfWork.Repository<Patient>().AddAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            var dto = new PatientDto
            {
                Id = patient.Id,
                IDNumber = patient.IDNumber,
                PatientName = patient.PatientName,
                Email = patient.Email,
                PhoneNumber = patient.PhoneNumber,
                DateOfBirth = patient.DateOfBirth,
                AppointmentDescription = patient.AppointmentDescription,
                TotalAppointments = 0
            };

            return Result<PatientDto>.Success(dto, "Patient created successfully");
        }
        catch (Exception ex)
        {
            return Result<PatientDto>.Failure($"Error creating patient: {ex.Message}");
        }
    }
}
