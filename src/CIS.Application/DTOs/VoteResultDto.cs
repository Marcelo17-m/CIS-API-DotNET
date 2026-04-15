namespace CIS.Application.DTOs
{
    public class VoteResultDto
    {
        public string Action { get; set; } = string.Empty;
        public int IdeaId { get; set; }
        public int AggregateScore { get; set; }
    }
}