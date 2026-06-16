using MediCare.Application.Common;
using MediCare.Application.Dtos;
using System.Net.Http.Json;
using System.Text.Json;

namespace MediCare.Client.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiService> _logger;

    public ApiService(IHttpClientFactory httpClientFactory, ILogger<ApiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _logger = logger;
    }

    public void SetAuthorizationToken(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    public void ClearAuthorizationToken()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    // Auth Methods
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
        return await response.Content.ReadFromJsonAsync<LoginResponse>();
    }

    public async Task<RegisterResponse?> RegisterAsync(RegisterRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
        return await response.Content.ReadFromJsonAsync<RegisterResponse>();
    }

    public async Task<LoginResponse?> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/refresh", request);
        return await response.Content.ReadFromJsonAsync<LoginResponse>();
    }

    // Dashboard Methods
    public async Task<Result<DashboardStatisticsDto>?> GetDashboardStatisticsAsync()
    {
        return await _httpClient.GetFromJsonAsync<Result<DashboardStatisticsDto>>("api/dashboard/statistics");
    }

    // Patient Methods
    public async Task<Result<List<PatientDto>>?> GetPatientsAsync(string? searchTerm = null)
    {
        var url = "api/patients";
        if (!string.IsNullOrEmpty(searchTerm))
            url += $"?searchTerm={Uri.EscapeDataString(searchTerm)}";
        return await _httpClient.GetFromJsonAsync<Result<List<PatientDto>>>(url);
    }

    public async Task<Result<PatientDto>?> GetPatientAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<Result<PatientDto>>($"api/patients/{id}");
    }

    public async Task<Result<PatientDto>?> CreatePatientAsync(CreatePatientRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/patients", request);
        return await response.Content.ReadFromJsonAsync<Result<PatientDto>>();
    }

    public async Task<Result<PatientDto>?> UpdatePatientAsync(Guid id, UpdatePatientRequest request)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/patients/{id}", request);
        return await response.Content.ReadFromJsonAsync<Result<PatientDto>>();
    }

    public async Task<Result?> DeletePatientAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"api/patients/{id}");
        return await response.Content.ReadFromJsonAsync<Result>();
    }

    // Doctor Methods
    public async Task<Result<List<DoctorDto>>?> GetDoctorsAsync(string? searchTerm = null, string? specialty = null, bool? onlyActive = null)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(searchTerm))
            queryParams.Add($"searchTerm={Uri.EscapeDataString(searchTerm)}");
        if (!string.IsNullOrEmpty(specialty))
            queryParams.Add($"specialty={Uri.EscapeDataString(specialty)}");
        if (onlyActive.HasValue)
            queryParams.Add($"onlyActive={onlyActive.Value}");

        var url = "api/doctors";
        if (queryParams.Any())
            url += "?" + string.Join("&", queryParams);

        return await _httpClient.GetFromJsonAsync<Result<List<DoctorDto>>>(url);
    }

    public async Task<Result<DoctorDto>?> GetDoctorAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<Result<DoctorDto>>($"api/doctors/{id}");
    }

    public async Task<Result<DoctorDto>?> CreateDoctorAsync(CreateDoctorRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/doctors", request);
        return await response.Content.ReadFromJsonAsync<Result<DoctorDto>>();
    }

    public async Task<Result<DoctorDto>?> UpdateDoctorAsync(Guid id, UpdateDoctorRequest request)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/doctors/{id}", request);
        return await response.Content.ReadFromJsonAsync<Result<DoctorDto>>();
    }

    public async Task<Result?> DeleteDoctorAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"api/doctors/{id}");
        return await response.Content.ReadFromJsonAsync<Result>();
    }

    // TimeSlot Methods
    public async Task<Result<List<TimeSlotDto>>?> GetTimeSlotsAsync(Guid? doctorId = null, DayOfWeek? dayOfWeek = null, DateTime? date = null, bool? onlyAvailable = null)
    {
        var queryParams = new List<string>();
        if (doctorId.HasValue)
            queryParams.Add($"doctorId={doctorId.Value}");
        if (dayOfWeek.HasValue)
            queryParams.Add($"dayOfWeek={(int)dayOfWeek.Value}");
        if (date.HasValue)
            queryParams.Add($"date={date.Value:yyyy-MM-dd}");
        if (onlyAvailable.HasValue)
            queryParams.Add($"onlyAvailable={onlyAvailable.Value}");

        var url = "api/timeslots";
        if (queryParams.Any())
            url += "?" + string.Join("&", queryParams);

        return await _httpClient.GetFromJsonAsync<Result<List<TimeSlotDto>>>(url);
    }

    public async Task<Result<TimeSlotDto>?> CreateTimeSlotAsync(CreateTimeSlotRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/timeslots", request);
        return await response.Content.ReadFromJsonAsync<Result<TimeSlotDto>>();
    }

    // Appointment Methods
    public async Task<Result<List<AppointmentDto>>?> GetAppointmentsAsync(DateTime? date = null, Guid? doctorId = null, Guid? patientId = null, Domain.Enums.AppointmentStatus? status = null)
    {
        var queryParams = new List<string>();
        if (date.HasValue)
            queryParams.Add($"date={date.Value:yyyy-MM-dd}");
        if (doctorId.HasValue)
            queryParams.Add($"doctorId={doctorId.Value}");
        if (patientId.HasValue)
            queryParams.Add($"patientId={patientId.Value}");
        if (status.HasValue)
            queryParams.Add($"status={(int)status.Value}");

        var url = "api/appointments";
        if (queryParams.Any())
            url += "?" + string.Join("&", queryParams);

        return await _httpClient.GetFromJsonAsync<Result<List<AppointmentDto>>>(url);
    }

    public async Task<Result<AppointmentStatisticsDto>?> GetAppointmentStatisticsAsync()
    {
        return await _httpClient.GetFromJsonAsync<Result<AppointmentStatisticsDto>>("api/appointments/statistics");
    }

    public async Task<Result<AppointmentDto>?> GetAppointmentAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<Result<AppointmentDto>>($"api/appointments/{id}");
    }

    public async Task<Result<AppointmentDto>?> CreateAppointmentAsync(CreateAppointmentRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/appointments", request);
        return await response.Content.ReadFromJsonAsync<Result<AppointmentDto>>();
    }

    public async Task<Result<AppointmentDto>?> UpdateAppointmentAsync(Guid id, UpdateAppointmentRequest request)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/appointments/{id}", request);
        return await response.Content.ReadFromJsonAsync<Result<AppointmentDto>>();
    }

    public async Task<Result?> DeleteAppointmentAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"api/appointments/{id}");
        return await response.Content.ReadFromJsonAsync<Result>();
    }
}
