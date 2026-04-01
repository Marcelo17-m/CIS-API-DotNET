using Microsoft.EntityFrameworkCore;
using CIS.Domain.Entities;

namespace CIS.Infrastructure.Persistence
{
    public class CisDbContext : DbContext
    {
        public CisDbContext(DbContextOptions<CisDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Idea> Ideas { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Vote>()
                .HasKey(v => new { v.UserId, v.IdeaId });

            mb.Entity<User>()
                .ToTable("users");

            mb.Entity<Topic>()
                .HasOne(t => t.Author)
                .WithMany(u => u.Topics)
                .HasForeignKey(t => t.AuthorId);

            mb.Entity<Idea>()
                .HasOne(i => i.Author)
                .WithMany(u => u.Ideas)
                .HasForeignKey(i => i.AuthorId);

            mb.Entity<Idea>()
                .HasOne(i => i.Topic)
                .WithMany(t => t.Ideas)
                .HasForeignKey(i => i.TopicId);

            mb.Entity<Vote>()
                .HasOne(v => v.User)
                .WithMany(u => u.Votes)
                .HasForeignKey(v => v.UserId)
<<<<<<< HEAD
                .OnDelete(DeleteBehavior.Restrict);
=======
                .OnDelete(DeleteBehavior.NoAction);
>>>>>>> origin/main

            mb.Entity<Vote>()
                .HasOne(v => v.Idea)
                .WithMany(i => i.Votes)
                .HasForeignKey(v => v.IdeaId);
        }
    }
}
