using MediCore.Application.Common;
using MediCore.Application.Dtos;
using MediCore.Domain.Entities;
using MediCore.Domain.Interfaces;
using MediatR;

namespace MediCore.Application.Commands.Doctors;

public class CreateDoctorCommand : IRequest<Result<DoctorDto>>
{
    public CreateDoctorRequest Request { get; set; } = null!;
}

public class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand, Result<DoctorDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateDoctorCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DoctorDto>> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Check if doctor with same email exists
            var existingDoctor = await _unitOfWork.Repository<Doctor>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(d => d.Email == request.Request.Email));

            if (existingDoctor != null)
                return Result<DoctorDto>.Failure("Doctor with this email already exists");

            var doctor = new Doctor
            {
                DoctorName = request.Request.DoctorName,
                Specialty = request.Request.Specialty,
                Email = request.Request.Email,
                PhoneNumber = request.Request.PhoneNumber,
                ImageUrl = request.Request.ImageUrl,
                IsActive = true
            };

            await _unitOfWork.Repository<Doctor>().AddAsync(doctor);
            await _unitOfWork.SaveChangesAsync();

            var dto = new DoctorDto
            {
                Id = doctor.Id,
                DoctorName = doctor.DoctorName,
                Specialty = doctor.Specialty,
                Email = doctor.Email,
                PhoneNumber = doctor.PhoneNumber,
                ImageUrl = doctor.ImageUrl,
                IsActive = doctor.IsActive,
                TotalAppointments = 0,
                TodayAppointments = 0
            };

            return Result<DoctorDto>.Success(dto, "Doctor created successfully");
        }
        catch (Exception ex)
        {
            return Result<DoctorDto>.Failure($"Error creating doctor: {ex.Message}");
        }
    }
}
