using MyMvvmApp.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyMvvmApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<AuthResponseDto?> LoginAsync(string email, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", new { email, password });
            if (!response.IsSuccessStatusCode) 
                return null;

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            var userJson = result.GetProperty("user");
            return new AuthResponseDto() 
            { 
                User = JsonSerializer.Deserialize<UserDto>(userJson.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }),
                AccessToken = JsonSerializer.Deserialize<string>(result.GetProperty("access_token")),
                RefreshToken = JsonSerializer.Deserialize<string>(result.GetProperty("refresh_token")),
            };
        }

        public async Task<UserDto?> RegisterAsync(string email, string name, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", new { email, password, name });
            if (!response.IsSuccessStatusCode) 
                return null;

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            return JsonSerializer.Deserialize<UserDto>(result.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        //public async Task<AuthResponseDto?> GetCurrentUserAsync(string accessToken)
        //{
        //    var request = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
        //    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        //    var response = await _httpClient.SendAsync(request);
        //    if (!response.IsSuccessStatusCode) 
        //        return null; 

        //    return await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        //}

        public async Task LogoutAsync(string refreshToken)
        {
            var payload = new { refresh_token = refreshToken };
            await _httpClient.PostAsJsonAsync("api/auth/logout", payload);
        }
    }
}
