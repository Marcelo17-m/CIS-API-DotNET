namespace CIS.Application.DTOs
{
    /// <summary>
    /// Request DTO for user registration.
    /// </summary>
    public class RegisterRequest
    {
        /// <summary>Desired username (login).</summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>User's password (plain text, will be forwarded to Java API).</summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>Full name of the user.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Email address of the user.</summary>
        public string Email { get; set; } = string.Empty;
    }
}