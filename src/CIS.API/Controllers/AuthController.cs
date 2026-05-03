using System;
using System.Threading.Tasks;
using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CIS.WebAPI.Controllers
{
    /// <summary>
    /// Controller that exposes authentication endpoints as a proxy to the Java User API.
    /// </summary>
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthProxyService _authProxy;

        public AuthController(IAuthProxyService authProxy)
        {
            _authProxy = authProxy;
        }

        #region Login

        /// <summary>
        /// Authenticates a user and returns a JWT token by forwarding credentials to the Java API.
        /// </summary>
        /// <param name="request">Login credentials (login and password).</param>
        /// <returns>JWT token if successful, otherwise 401 or 400.</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var result = await _authProxy.LoginAsync(request);
                return Ok(result);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("401"))
            {
                return Unauthorized(new { error = "Invalid credentials" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        #endregion

        #region Register

        /// <summary>
        /// Registers a new user by forwarding the data to the Java API.
        /// </summary>
        /// <param name="request">User registration data (login, password, name, email).</param>
        /// <returns>The created user object (201 Created) or 400 if error.</returns>
        [HttpPost("register")]
        [ProducesResponseType(typeof(object), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var result = await _authProxy.RegisterAsync(request);
                return StatusCode(201, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        #endregion
    }
}