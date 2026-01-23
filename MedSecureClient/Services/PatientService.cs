using Domain.DTOs.Patient;
using Domain.Interfaces;
using MedSecure.BlazorUI.Services;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MedSecure.Client.Services
{
    public class PatientService : IPatientService
    {
        private readonly HttpClient http;
        private readonly TokenService tokenService;

        private const string BaseUrl = "api/patient";

        public PatientService(HttpClient http, TokenService tokenService)
        {
            this.http = http;
            this.tokenService = tokenService;
        }

        private async Task AddAuthHeader()
        {
            var token = await tokenService.GetTokenAsync();

            if (!string.IsNullOrWhiteSpace(token))
            {
                http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<PatientDto>> GetAllAsync()
        {
            await AddAuthHeader();

            var response = await http.GetFromJsonAsync<List<PatientDto>>(BaseUrl);
            return response ?? new List<PatientDto>();
        }

        public async Task<PatientDto?> GetByIdAsync(int id)
        {
            await AddAuthHeader();

            try
            {
                return await http.GetFromJsonAsync<PatientDto>($"{BaseUrl}/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task Create(PatientCreateDto dto)
        {
            await AddAuthHeader();

            var response = await http.PostAsJsonAsync(BaseUrl, dto);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new ApplicationException(errorContent);
            }
            //response.EnsureSuccessStatusCode();
        }

        public async Task<bool> Update(PatientUpdateDto dto)
        {
            await AddAuthHeader();

            var response = await http.PutAsJsonAsync($"{BaseUrl}/{dto.Id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task Delete(int id)
        {
            await AddAuthHeader();

            var response = await http.DeleteAsync($"{BaseUrl}/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
