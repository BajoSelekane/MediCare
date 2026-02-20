using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Commands.Doctors;

public class UpdateDoctorCommand : IRequest<Result<DoctorDto>>
{
    public UpdateDoctorRequest Request { get; set; } = null!;
}

public class UpdateDoctorCommandHandler : IRequestHandler<UpdateDoctorCommand, Result<DoctorDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDoctorCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DoctorDto>> Handle(UpdateDoctorCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == request.Request.Id));

            if (doctor == null)
                return Result<DoctorDto>.Failure("Doctor not found");

            doctor.DoctorName = request.Request.DoctorName;
            doctor.Specialty = request.Request.Specialty;
            doctor.Email = request.Request.Email;
            doctor.PhoneNumber = request.Request.PhoneNumber;
            doctor.ImageUrl = request.Request.ImageUrl;
            doctor.IsActive = request.Request.IsActive;
            doctor.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<Doctor>().UpdateAsync(doctor);
            await _unitOfWork.SaveChangesAsync();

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

            return Result<DoctorDto>.Success(dto, "Doctor updated successfully");
        }
        catch (Exception ex)
        {
            return Result<DoctorDto>.Failure($"Error updating doctor: {ex.Message}");
        }
    }
}
