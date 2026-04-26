namespace CIS.API.Configuration
{
    /// <summary>
    /// Configuration options for the maintenance notification system.
    /// Controlled via environment variables or appsettings.json.
    /// </summary>
    public class MaintenanceOptions
    {
        public const string SectionName = "Maintenance";

        /// <summary>Whether maintenance mode is active.</summary>
        public bool Enabled { get; set; } = false;

        /// <summary>
        /// If true, blocks all requests with 503.
        /// If false, only adds a warning header.
        /// </summary>
        public bool Block { get; set; } = false;

        /// <summary>Message shown to users.</summary>
        public string Message { get; set; } = "The system is currently under maintenance. Please try again later.";

        /// <summary>When the maintenance is scheduled (ISO 8601).</summary>
        public string ScheduledAt { get; set; } = string.Empty;
    }
}