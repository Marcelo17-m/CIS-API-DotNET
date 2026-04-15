namespace CIS.Domain.Entities
{
    public class Vote
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public virtual User? User { get; set; }
        public int IdeaId { get; set; }
        public virtual Idea? Idea { get; set; }
        public int Value { get; set; } 
        public DateTime VotedAt { get; set; } = DateTime.UtcNow;
    }
}
