namespace CIS.Application.DTOs
{
    public class VoteDto
    {
        public int IdeaId { get; set; }
        public int UserId { get; set; }
        public DateTime VotedAt { get; set; }
    }
}
