using Blazored.LocalStorage;
using GurukulPro.BlazorClient.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace GurukulPro.BlazorClient.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;

    public AuthService(HttpClient http, ILocalStorageService localStorage)
    {
        _http = http;
        _localStorage = localStorage;
    }

    public async Task<(bool Success, string? Error)> LoginAsync(LoginRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            return (false, error?.Error ?? "Login failed");
        }
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (result is null) return (false, "Invalid response");
        await _localStorage.SetItemAsync("auth_token", result.Token);
        await _localStorage.SetItemAsync("user", result.User);
        SetAuthHeader(result.Token);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> RegisterAsync(RegisterSchoolRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            return (false, error?.Error ?? "Registration failed");
        }
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (result is null) return (false, "Invalid response");
        await _localStorage.SetItemAsync("auth_token", result.Token);
        await _localStorage.SetItemAsync("user", result.User);
        SetAuthHeader(result.Token);
        return (true, null);
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("auth_token");
        await _localStorage.RemoveItemAsync("user");
        _http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("auth_token");
        return !string.IsNullOrEmpty(token);
    }

    public async Task<UserInfo?> GetCurrentUserAsync()
    {
        return await _localStorage.GetItemAsync<UserInfo>("user");
    }

    public async Task InitializeAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("auth_token");
        if (!string.IsNullOrEmpty(token))
            SetAuthHeader(token);
    }

    private void SetAuthHeader(string token)
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
}

public record ErrorResponse(string Error);
