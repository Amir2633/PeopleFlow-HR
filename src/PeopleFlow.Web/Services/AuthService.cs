using System.Net.Http.Json;
using System.Text.Json;

namespace PeopleFlow.Web.Services;

public sealed class AuthService
{
    private readonly HttpClient _http;
    public AuthService(HttpClient http) => _http = http;

    public async Task<(bool Success, string? Error)> LoginAsync(string email, string password)
    {
        var res = await _http.PostAsJsonAsync("/api/v1/auth/login?useCookies=true", new { email, password });
        if (res.IsSuccessStatusCode) return (true, null);
        var text = await res.Content.ReadAsStringAsync();
        return (false, text);
    }

    public async Task LogoutAsync() => await _http.PostAsync("/api/v1/auth/logout", null);
}