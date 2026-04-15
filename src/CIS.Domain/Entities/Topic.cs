namespace CIS.Domain.Entities
{
    public class Topic
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string AuthorId { get; set; } = string.Empty;

        public bool Active { get; set; } = true;

        public virtual User? Author { get; set; }

        public virtual ICollection<Idea> Ideas { get; set; } = new List<Idea>();
    }
}