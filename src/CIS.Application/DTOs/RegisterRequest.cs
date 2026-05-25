namespace CIS.Application.DTOs
{
    /// <summary>
    /// Request DTO for user registration.
    /// </summary>
    public class RegisterRequest
    {
        public string Login    { get; set; } = string.Empty;
        public string Name     { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}