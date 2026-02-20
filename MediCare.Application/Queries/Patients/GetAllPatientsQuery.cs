using MediCore.Application.Common;
using MediCore.Application.Dtos;
using MediCore.Domain.Entities;
using MediCore.Domain.Interfaces;
using MediatR;

namespace MediCore.Application.Queries.Patients;

public class GetAllPatientsQuery : IRequest<Result<List<PatientDto>>>
{
    public string? SearchTerm { get; set; }
}

public class GetAllPatientsQueryHandler : IRequestHandler<GetAllPatientsQuery, Result<List<PatientDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllPatientsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<PatientDto>>> Handle(GetAllPatientsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var patients = await _unitOfWork.Repository<Patient>().GetAllAsync();
            var filteredPatients = patients.Where(p => !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchLower = request.SearchTerm.ToLower();
                filteredPatients = filteredPatients.Where(p =>
                    p.PatientName.ToLower().Contains(searchLower) ||
                    p.IDNumber.ToLower().Contains(searchLower) ||
                    p.Email.ToLower().Contains(searchLower) ||
                    p.PhoneNumber.Contains(searchLower));
            }

            var dtos = new List<PatientDto>();
            foreach (var patient in filteredPatients.OrderBy(p => p.PatientName))
            {
                var totalAppointments = await _unitOfWork.Repository<Appointment>()
                    .CountAsync(a => a.PatientId == patient.Id && !a.IsDeleted);

                dtos.Add(new PatientDto
                {
                    Id = patient.Id,
                    IDNumber = patient.IDNumber,
                    PatientName = patient.PatientName,
                    Email = patient.Email,
                    PhoneNumber = patient.PhoneNumber,
                    DateOfBirth = patient.DateOfBirth,
                    AppointmentDescription = patient.AppointmentDescription,
                    TotalAppointments = totalAppointments
                });
            }

            return Result<List<PatientDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<PatientDto>>.Failure($"Error retrieving patients: {ex.Message}");
        }
    }
}
