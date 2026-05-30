using MediCare.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace MediCare.Infrastructure.Services;

public class TwilioSmsService : ISmsService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<TwilioSmsService> _logger;
    private readonly string _fromPhoneNumber;
    private readonly bool _isEnabled;

    public TwilioSmsService(IConfiguration configuration, ILogger<TwilioSmsService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        var accountSid = _configuration["Twilio:AccountSid"];
        var authToken = _configuration["Twilio:AuthToken"];
        _fromPhoneNumber = _configuration["Twilio:FromPhoneNumber"] ?? "";
        _isEnabled = !string.IsNullOrEmpty(accountSid) && !string.IsNullOrEmpty(authToken);

        if (_isEnabled)
        {
            TwilioClient.Init(accountSid, authToken);
        }
        else
        {
            _logger.LogWarning("Twilio SMS service is not configured. SMS notifications will be logged but not sent.");
        }
    }

    public async Task<bool> SendSmsAsync(string toPhoneNumber, string message)
    {
        try
        {
            if (!_isEnabled)
            {
                _logger.LogInformation("[SMS SIMULATION] To: {To}, Message: {Message}", toPhoneNumber, message);
                return true;
            }

            // Format phone number if needed
            if (!toPhoneNumber.StartsWith("+"))
            {
                toPhoneNumber = "+" + toPhoneNumber.TrimStart('0');
            }

            var messageResponse = await MessageResource.CreateAsync(
                to: new PhoneNumber(toPhoneNumber),
                from: new PhoneNumber(_fromPhoneNumber),
                body: message
            );

            if (messageResponse.ErrorCode != null)
            {
                _logger.LogError("Failed to send SMS: {Error}", messageResponse.ErrorMessage);
                return false;
            }

            _logger.LogInformation("SMS sent successfully. SID: {Sid}", messageResponse.Sid);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending SMS to {To}", toPhoneNumber);
            return false;
        }
    }

    public async Task<bool> SendAppointmentConfirmationAsync(string toPhoneNumber, string patientName, string doctorName, DateTime appointmentDate, TimeSpan startTime)
    {
        var message = $"Hello {patientName}, your appointment with Dr. {doctorName} has been confirmed for {appointmentDate:dddd, MMMM d, yyyy} at {startTime:hh\\:mm tt}. Please arrive 15 minutes early. - MediCare Hospital";
        return await SendSmsAsync(toPhoneNumber, message);
    }

    public async Task<bool> SendAppointmentReminderAsync(string toPhoneNumber, string patientName, string doctorName, DateTime appointmentDate, TimeSpan startTime)
    {
        var message = $"Reminder: Hi {patientName}, you have an appointment with Dr. {doctorName} tomorrow at {startTime:hh\\:mm tt}. See you then! - MediCare Hospital";
        return await SendSmsAsync(toPhoneNumber, message);
    }

    public async Task<bool> SendAppointmentCancellationAsync(string toPhoneNumber, string patientName, string doctorName, DateTime appointmentDate)
    {
        var message = $"Hello {patientName}, your appointment with Dr. {doctorName} scheduled for {appointmentDate:dddd, MMMM d, yyyy} has been cancelled. Please contact us to reschedule. - MediCare Hospital";
        return await SendSmsAsync(toPhoneNumber, message);
    }
}
