using System.Threading.Tasks;
using CIS.Application.DTOs;

namespace CIS.Application.Interfaces
{
    /// <summary>
    /// Proxy service that forwards authentication requests to the Java User API.
    /// </summary>
    public interface IAuthProxyService
    {
        /// <summary>Forwards login credentials to Java API and returns the JWT token.</summary>
        Task<LoginResponse> LoginAsync(LoginRequest request);

        /// <summary>Forwards registration data to Java API and returns the created user.</summary>
        Task<object> RegisterAsync(RegisterRequest request);
    }
}