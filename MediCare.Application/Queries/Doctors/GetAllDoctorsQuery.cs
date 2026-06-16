using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Queries.Doctors;

public class GetAllDoctorsQuery : IRequest<Result<List<DoctorDto>>>
{
    public string? SearchTerm { get; set; }
    public string? Specialty { get; set; }
    public bool? OnlyActive { get; set; }
}

public class GetAllDoctorsQueryHandler : IRequestHandler<GetAllDoctorsQuery, Result<List<DoctorDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllDoctorsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<DoctorDto>>> Handle(GetAllDoctorsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var doctors = await _unitOfWork.Repository<Doctor>().GetAllAsync();
            var filteredDoctors = doctors.Where(d => !d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchLower = request.SearchTerm.ToLower();
                filteredDoctors = filteredDoctors.Where(d =>
                    d.DoctorName.ToLower().Contains(searchLower) ||
                    d.Email.ToLower().Contains(searchLower) ||
                    d.Specialty.ToLower().Contains(searchLower));
            }

            if (!string.IsNullOrWhiteSpace(request.Specialty))
            {
                filteredDoctors = filteredDoctors.Where(d =>
                    d.Specialty.ToLower() == request.Specialty.ToLower());
            }

            if (request.OnlyActive.HasValue && request.OnlyActive.Value)
            {
                filteredDoctors = filteredDoctors.Where(d => d.IsActive);
            }

            var today = DateTime.UtcNow.Date;
            var dtos = new List<DoctorDto>();

            foreach (var doctor in filteredDoctors.OrderBy(d => d.DoctorName))
            {
                var totalAppointments = await _unitOfWork.Repository<Appointment>()
                    .CountAsync(a => a.DoctorId == doctor.Id && !a.IsDeleted);

                var todayAppointments = await _unitOfWork.Repository<Appointment>()
                    .CountAsync(a => a.DoctorId == doctor.Id && !a.IsDeleted && 
                        a.AppointmentDate.Date == today);

                dtos.Add(new DoctorDto
                {
                    Id = doctor.Id,
                    DoctorName = doctor.DoctorName,
                    Specialty = doctor.Specialty,
                    Email = doctor.Email,
                    PhoneNumber = doctor.PhoneNumber,
                    ImageUrl = doctor.ImageUrl,
                    IsActive = doctor.IsActive,
                    TotalAppointments = totalAppointments,
                    TodayAppointments = todayAppointments
                });
            }

            return Result<List<DoctorDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<DoctorDto>>.Failure($"Error retrieving doctors: {ex.Message}");
        }
    }
}
