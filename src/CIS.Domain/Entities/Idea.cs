namespace CIS.Domain.Entities
{
    public class Idea
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public bool Active { get; set; } = true;
        public int TopicId { get; set; }
        public virtual Topic? Topic { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public virtual User? Author { get; set; }
        public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
        
    }
}
