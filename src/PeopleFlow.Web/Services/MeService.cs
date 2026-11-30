using System.Net.Http.Json;
using PeopleFlow.Contracts.Identity;

namespace PeopleFlow.Web.Services;

public sealed class MeService
{
    private readonly HttpClient _http;
    public MeService(HttpClient http) => _http = http;

    public async Task<MeResponse?> GetAsync()
    {
        try { return await _http.GetFromJsonAsync<MeResponse>("/api/v1/me"); }
        catch { return null; }
    }
}