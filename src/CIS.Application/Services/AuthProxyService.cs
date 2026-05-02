using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CIS.Application.Services
{
    /// <summary>
    /// Proxy service that forwards authentication requests to the Java User API.
    /// </summary>
    public class AuthProxyService : IAuthProxyService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthProxyService"/> class.
        /// </summary>
        /// <param name="configuration">Application configuration to read UsersApi:BaseUrl.</param>
        public AuthProxyService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _baseUrl = configuration["UsersApi:BaseUrl"] ?? "http://localhost:8080/api/v1";
        }

        #region IAuthProxyService implementation

        /// <inheritdoc />
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/auth/login", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>()
                ?? throw new InvalidOperationException("Failed to deserialize login response: null result.");

            return result;
        }

        /// <inheritdoc />
        public async Task<object> RegisterAsync(RegisterRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/users", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<object>()
                ?? throw new InvalidOperationException("Failed to deserialize register response: null result.");

            return result;
        }

        #endregion
    }
}