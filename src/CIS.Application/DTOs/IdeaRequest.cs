namespace CIS.Application.DTOs;
using System.ComponentModel.DataAnnotations;

public class IdeaRequest
{
    [Required(ErrorMessage = "ECIS-IDEA-001: Title is required")]
    [MaxLength(100, ErrorMessage = "ECIS-IDEA-002: Title exceeds max length")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ECIS-IDEA-003: Description is required")]
    [MaxLength(1000, ErrorMessage = "ECIS-IDEA-004: Description exceeds max length")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "ECIS-IDEA-005: TopicId is required")]
    public int TopicId { get; set; }

}