namespace CIS.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public virtual ICollection<Topic> Topics { get; set; } = new List<Topic>();
        public virtual ICollection<Idea> Ideas { get; set; } = new List<Idea>();
        public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
