using MediCore.Application.Common;
using MediCore.Application.Dtos;
using MediCore.Domain.Entities;
using MediCore.Domain.Interfaces;
using MediatR;

namespace MediCore.Application.Queries.Doctors;

public class GetDoctorByIdQuery : IRequest<Result<DoctorDto>>
{
    public Guid Id { get; set; }
}

public class GetDoctorByIdQueryHandler : IRequestHandler<GetDoctorByIdQuery, Result<DoctorDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDoctorByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DoctorDto>> Handle(GetDoctorByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == request.Id && !d.IsDeleted));

            if (doctor == null)
                return Result<DoctorDto>.Failure("Doctor not found");

            var today = DateTime.UtcNow.Date;
            var totalAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => a.DoctorId == doctor.Id && !a.IsDeleted);

            var todayAppointments = await _unitOfWork.Repository<Appointment>()
                .CountAsync(a => a.DoctorId == doctor.Id && !a.IsDeleted && 
                    a.AppointmentDate.Date == today);

            var dto = new DoctorDto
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
            };

            return Result<DoctorDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<DoctorDto>.Failure($"Error retrieving doctor: {ex.Message}");
        }
    }
}
