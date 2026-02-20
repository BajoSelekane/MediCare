using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Commands.TimeSlots;

public class CreateTimeSlotCommand : IRequest<Result<TimeSlotDto>>
{
    public CreateTimeSlotRequest Request { get; set; } = null!;
}

public class CreateTimeSlotCommandHandler : IRequestHandler<CreateTimeSlotCommand, Result<TimeSlotDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateTimeSlotCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TimeSlotDto>> Handle(CreateTimeSlotCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate doctor exists
            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetAllAsync()
                .ContinueWith(r => r.Result.FirstOrDefault(d => d.Id == request.Request.DoctorId));

            if (doctor == null)
                return Result<TimeSlotDto>.Failure("Doctor not found");

            // Check for overlapping time slots
            var existingSlots = await _unitOfWork.Repository<TimeSlot>()
                .FindAsync(ts => ts.DoctorId == request.Request.DoctorId && 
                    ts.DayOfWeek == request.Request.DayOfWeek &&
                    !ts.IsDeleted);

            foreach (var slot in existingSlots)
            {
                if (request.Request.StartTime < slot.EndTime && request.Request.EndTime > slot.StartTime)
                {
                    return Result<TimeSlotDto>.Failure("Time slot overlaps with an existing slot");
                }
            }

            var timeSlot = new TimeSlot
            {
                DoctorId = request.Request.DoctorId.Value,
                DayOfWeek = request.Request.DayOfWeek.Value,
                StartTime = request.Request.StartTime.Value,
                EndTime = request.Request.EndTime.Value,
                MaxAppointments = request.Request.MaxAppointments,
                IsAvailable = true,
                BookedAppointments = 0,
                Status = Domain.Enums.SlotStatus.Available
            };

            await _unitOfWork.Repository<TimeSlot>().AddAsync(timeSlot);
            await _unitOfWork.SaveChangesAsync();

            var dto = new TimeSlotDto
            {
                Id = timeSlot.Id,
                DoctorId = timeSlot.DoctorId,
                DoctorName = doctor.DoctorName,
                DoctorSpecialty = doctor.Specialty,
                DayOfWeek = timeSlot.DayOfWeek,
                StartTime = timeSlot.StartTime,
                EndTime = timeSlot.EndTime,
                IsAvailable = timeSlot.IsAvailable,
                MaxAppointments = timeSlot.MaxAppointments,
                BookedAppointments = timeSlot.BookedAppointments,
                Status = timeSlot.Status
            };

            return Result<TimeSlotDto>.Success(dto, "Time slot created successfully");
        }
        catch (Exception ex)
        {
            return Result<TimeSlotDto>.Failure($"Error creating time slot: {ex.Message}");
        }
    }
}
