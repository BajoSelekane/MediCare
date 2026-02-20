using MediCare.Application.Common;
using MediCare.Application.Dtos;
using MediCare.Domain.Entities;
using MediCare.Domain.Enums;
using MediCare.Domain.Interfaces;
using MediatR;

namespace MediCare.Application.Queries.Appointments;

public class GetAllAppointmentsQuery : IRequest<Result<List<AppointmentDto>>>
{
    public DateTime? Date { get; set; }
    public Guid? DoctorId { get; set; }
    public Guid? PatientId { get; set; }
    public AppointmentStatus? Status { get; set; }
}

public class GetAllAppointmentsQueryHandler : IRequestHandler<GetAllAppointmentsQuery, Result<List<AppointmentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllAppointmentsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<AppointmentDto>>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var appointments = await _unitOfWork.Repository<Appointment>().GetAllAsync();
            
            // Apply filters
            var filteredAppointments = appointments.Where(a => !a.IsDeleted);
            
            if (request.Date.HasValue)
                filteredAppointments = filteredAppointments.Where(a => a.AppointmentDate.Date == request.Date.Value.Date);
            
            if (request.DoctorId.HasValue)
                filteredAppointments = filteredAppointments.Where(a => a.DoctorId == request.DoctorId.Value);
            
            if (request.PatientId.HasValue)
                filteredAppointments = filteredAppointments.Where(a => a.PatientId == request.PatientId.Value);
            
            if (request.Status.HasValue)
                filteredAppointments = filteredAppointments.Where(a => a.Status == request.Status.Value);

            var patients = await _unitOfWork.Repository<Patient>().GetAllAsync();
            var doctors = await _unitOfWork.Repository<Doctor>().GetAllAsync();
            var timeSlots = await _unitOfWork.Repository<TimeSlot>().GetAllAsync();

            var dtos = filteredAppointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = patients.FirstOrDefault(p => p.Id == a.PatientId)?.PatientName ?? "Unknown",
                PatientPhoneNumber = patients.FirstOrDefault(p => p.Id == a.PatientId)?.PhoneNumber ?? "",
                DoctorId = a.DoctorId,
                DoctorName = doctors.FirstOrDefault(d => d.Id == a.DoctorId)?.DoctorName ?? "Unknown",
                DoctorSpecialty = doctors.FirstOrDefault(d => d.Id == a.DoctorId)?.Specialty ?? "",
                TimeSlotId = a.TimeSlotId,
                PhoneNumber = a.PhoneNumber,
                AppointmentDate = a.AppointmentDate,
                StartTime = timeSlots.FirstOrDefault(ts => ts.Id == a.TimeSlotId)?.StartTime ?? TimeSpan.Zero,
                EndTime = a.EndTime,
                AppointmentDescription = a.AppointmentDescription,
                Status = a.Status,
                Notes = a.Notes,
                SmsNotificationSent = a.SmsNotificationSent,
                CreatedAt = a.CreatedAt
            }).OrderByDescending(a => a.AppointmentDate).ToList();

            return Result<List<AppointmentDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<AppointmentDto>>.Failure($"Error retrieving appointments: {ex.Message}");
        }
    }
}
