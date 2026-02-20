namespace MediCare.Domain.Interfaces;

public interface ISmsService
{
    Task<bool> SendSmsAsync(string toPhoneNumber, string message);
    Task<bool> SendAppointmentConfirmationAsync(string toPhoneNumber, string patientName, string doctorName, DateTime appointmentDate, TimeSpan startTime);
    Task<bool> SendAppointmentReminderAsync(string toPhoneNumber, string patientName, string doctorName, DateTime appointmentDate, TimeSpan startTime);
    Task<bool> SendAppointmentCancellationAsync(string toPhoneNumber, string patientName, string doctorName, DateTime appointmentDate);
}
