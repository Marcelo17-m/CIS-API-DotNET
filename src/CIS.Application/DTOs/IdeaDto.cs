namespace CIS.Application.DTOs
{
    public class IdeaDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public int TopicId { get; set; }
        public int VoteCount { get; set; }
        public int Score { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class IdeaCreateUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
