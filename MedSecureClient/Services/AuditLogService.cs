using Domain.DTOs;
using MedSecure.BlazorUI.Services;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class AuditLogService
{
    private readonly HttpClient _http;
    private readonly TokenService _tokenService;

    public AuditLogService(HttpClient http, TokenService tokenService)
    {
        _http = http;
        _tokenService = tokenService;
    }

    public async Task<List<AuditLogDto>> GetLogsAsync()
    {
        // Token uthayen
        var token = await _tokenService.GetTokenAsync();

        // Request banayen
        var request = new HttpRequestMessage(HttpMethod.Get, "api/AuditLog");

        // Token header mein lagayen (Jaise aap baaki jagah kar rahay hain)
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.SendAsync(request);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<List<AuditLogDto>>() ?? new();
        }

        return new List<AuditLogDto>();
    }
}