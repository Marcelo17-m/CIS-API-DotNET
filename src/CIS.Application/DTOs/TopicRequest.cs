using System.ComponentModel.DataAnnotations;

namespace CIS.Application.DTOs
{
    public class TopicRequest
    {
        [Required(ErrorMessage = "ECIS-TOPIC-001: Title is required")]
        [MaxLength(100, ErrorMessage = "ECIS-TOPIC-002: Title exceeds max length")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "ECIS-TOPIC-003: Description exceeds max length")]
        public string? Description { get; set; }
    }
}