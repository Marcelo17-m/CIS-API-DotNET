namespace CIS.Domain.Entities
{
    public class Vote
    {
        public int UserId { get; set; }
        public virtual User? User { get; set; }
        public int IdeaId { get; set; }
        public virtual Idea? Idea { get; set; }
        public DateTime VotedAt { get; set; } = DateTime.UtcNow;
    }
}
