using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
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

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthProxyService"/> class.
        /// </summary>
        /// <param name="configuration">Application configuration to read UsersApi:BaseUrl.</param>
        public AuthProxyService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _baseUrl = configuration["UsersApi:BaseUrl"] ?? "http://localhost:8080";
        }

        #region IAuthProxyService implementation

        /// <inheritdoc />
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var payload = new
            {
                login = request.Login,
                password = request.Password
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/auth/login", payload, _jsonOptions);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"Error {(int)response.StatusCode}",
                    inner: null,
                    statusCode: response.StatusCode);

            return await response.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions)
                ?? throw new InvalidOperationException("Null login response.");
        }

        /// <inheritdoc />
        public async Task RegisterAsync(RegisterRequest request)
        {
            var payload = new
            {
                name     = request.Name,
                login    = request.Login,
                password = request.Password
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/auth/register", payload, _jsonOptions);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"Error {(int)response.StatusCode}",
                    inner: null,
                    statusCode: response.StatusCode);
        }

        #endregion
    }
}