using MediCore.Application.Common;
using MediCore.Application.Dtos;
using MediCore.Domain.Entities;
using MediCore.Domain.Interfaces;
using MediatR;

namespace MediCore.Application.Queries.TimeSlots;

public class GetAllTimeSlotsQuery : IRequest<Result<List<TimeSlotDto>>>
{
    public TimeSlotFilterRequest? Filter { get; set; }
}

public class GetAllTimeSlotsQueryHandler : IRequestHandler<GetAllTimeSlotsQuery, Result<List<TimeSlotDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllTimeSlotsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<TimeSlotDto>>> Handle(GetAllTimeSlotsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var timeSlots = await _unitOfWork.Repository<TimeSlot>().GetAllAsync();
            var filteredTimeSlots = timeSlots.Where(ts => !ts.IsDeleted);

            if (request.Filter != null)
            {
                if (request.Filter.DoctorId.HasValue)
                    filteredTimeSlots = filteredTimeSlots.Where(ts => ts.DoctorId == request.Filter.DoctorId.Value);

                if (request.Filter.DayOfWeek.HasValue)
                    filteredTimeSlots = filteredTimeSlots.Where(ts => ts.DayOfWeek == request.Filter.DayOfWeek.Value);

                if (request.Filter.Date.HasValue)
                {
                    var dayOfWeek = request.Filter.Date.Value.DayOfWeek;
                    filteredTimeSlots = filteredTimeSlots.Where(ts => ts.DayOfWeek == dayOfWeek);
                }

                if (request.Filter.OnlyAvailable.HasValue && request.Filter.OnlyAvailable.Value)
                    filteredTimeSlots = filteredTimeSlots.Where(ts => ts.HasAvailableSlots);
            }

            var doctors = await _unitOfWork.Repository<Doctor>().GetAllAsync();

            var dtos = filteredTimeSlots.Select(ts =>
            {
                var doctor = doctors.FirstOrDefault(d => d.Id == ts.DoctorId);
                return new TimeSlotDto
                {
                    Id = ts.Id,
                    DoctorId = ts.DoctorId,
                    DoctorName = doctor?.DoctorName ?? "Unknown",
                    DoctorSpecialty = doctor?.Specialty ?? "",
                    DayOfWeek = ts.DayOfWeek,
                    StartTime = ts.StartTime,
                    EndTime = ts.EndTime,
                    IsAvailable = ts.IsAvailable,
                    MaxAppointments = ts.MaxAppointments,
                    BookedAppointments = ts.BookedAppointments,
                    Status = ts.Status
                };
            }).OrderBy(ts => ts.DayOfWeek).ThenBy(ts => ts.StartTime).ToList();

            return Result<List<TimeSlotDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<TimeSlotDto>>.Failure($"Error retrieving time slots: {ex.Message}");
        }
    }
}
