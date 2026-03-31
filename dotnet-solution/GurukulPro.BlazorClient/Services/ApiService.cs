using GurukulPro.BlazorClient.Models;
using System.Net.Http.Json;

namespace GurukulPro.BlazorClient.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<DashboardStatsDto?> GetDashboardStatsAsync()
    {
        return await _http.GetFromJsonAsync<DashboardStatsDto>("api/dashboard/stats");
    }

    public async Task<PagedResult<StudentDto>?> GetStudentsAsync(int page = 1, int pageSize = 10, string? classFilter = null, string? sectionFilter = null)
    {
        var url = $"api/students?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(classFilter)) url += $"&classFilter={classFilter}";
        if (!string.IsNullOrEmpty(sectionFilter)) url += $"&sectionFilter={sectionFilter}";
        return await _http.GetFromJsonAsync<PagedResult<StudentDto>>(url);
    }

    public async Task<StudentDto?> GetStudentAsync(Guid id)
    {
        return await _http.GetFromJsonAsync<StudentDto>($"api/students/{id}");
    }

    public async Task<PagedResult<StaffDto>?> GetStaffAsync(int page = 1, int pageSize = 20, string? category = null)
    {
        var url = $"api/staff?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(category)) url += $"&category={category}";
        return await _http.GetFromJsonAsync<PagedResult<StaffDto>>(url);
    }

    public async Task<StaffDto?> GetStaffMemberAsync(Guid id)
    {
        return await _http.GetFromJsonAsync<StaffDto>($"api/staff/{id}");
    }

    public async Task<PagedResult<NoticeDto>?> GetNoticesAsync(int page = 1, int pageSize = 20)
    {
        return await _http.GetFromJsonAsync<PagedResult<NoticeDto>>($"api/notices?page={page}&pageSize={pageSize}");
    }

    public async Task<PagedResult<AdmissionDto>?> GetAdmissionsAsync(int page = 1, int pageSize = 20, string? status = null)
    {
        var url = $"api/admissions?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(status)) url += $"&status={status}";
        return await _http.GetFromJsonAsync<PagedResult<AdmissionDto>>(url);
    }
}
