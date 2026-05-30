using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Queries.Patients;

public class GetPatientByIdQuery : IRequest<Result<PatientDto>>
{
    public Guid Id { get; set; }
}

public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, Result<PatientDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPatientByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PatientDto>> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var patient = await _unitOfWork.Repository<Patient>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(p => p.Id == request.Id && !p.IsDeleted));

            if (patient == null)
                return Result<PatientDto>.Failure("Patient not found");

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

            return Result<PatientDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<PatientDto>.Failure($"Error retrieving patient: {ex.Message}");
        }
    }
}
