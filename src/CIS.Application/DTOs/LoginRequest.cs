namespace CIS.Application.DTOs
{
    /// <summary>
    /// Request DTO for user login.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>Username (login) of the user.</summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>User's password (plain text, will be forwarded to Java API).</summary>
        public string Password { get; set; } = string.Empty;
    }
}