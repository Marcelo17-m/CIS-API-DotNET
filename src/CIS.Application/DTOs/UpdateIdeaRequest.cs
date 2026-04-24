using System.ComponentModel.DataAnnotations;
namespace CIS.Application.DTOs
{
    /// <summary>
    /// Request payload for updating an existing idea.
    /// All fields are optional — only provided fields are updated.
    /// </summary>
    public class UpdateIdeaRequest
    {
        [MaxLength(100, ErrorMessage = "ECIS-IDEA-002: Title exceeds max length")]
        public string? Title { get; set; }

        [MaxLength(1000, ErrorMessage = "ECIS-IDEA-004: Description exceeds max length")]
        public string? Description { get; set; }

        public int? TopicId { get; set; }
    }
}
