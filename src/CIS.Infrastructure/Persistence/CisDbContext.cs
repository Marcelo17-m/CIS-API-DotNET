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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region User configuration
            modelBuilder.Entity<User>()
                .ToTable("users");
            #endregion

            #region Topic configuration
            modelBuilder.Entity<Topic>(entity =>
            {
                entity.ToTable("topics");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title).HasMaxLength(200).IsRequired();
                entity.Property(t => t.Description).IsRequired();
                entity.Property(t => t.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(t => t.Active).HasDefaultValue(true);
                entity.HasOne(t => t.Author)
                    .WithMany(u => u.Topics)
                    .HasForeignKey(t => t.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region Idea configuration
            modelBuilder.Entity<Idea>(entity =>
            {
                entity.ToTable("ideas");

                entity.Property(i => i.Title)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(i => i.Description)
                    .IsRequired()
                    .HasColumnName("Content"); 

                entity.Property(i => i.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(i => i.AuthorId)
                    .HasColumnName("UserId");
                    
                entity.Property(i => i.Active)
                    .HasDefaultValue(true);

                entity.HasOne(i => i.Topic)
                    .WithMany(t => t.Ideas)
                    .HasForeignKey(i => i.TopicId) 
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Author)
                    .WithMany(t => t.Ideas)
                    .HasForeignKey(i => i.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            #endregion

            #region Vote configuration
            modelBuilder.Entity<Vote>(entity =>
            {
                entity.ToTable("votes");
                entity.HasKey(v => v.Id);
                entity.Property(v => v.Value)
                    .IsRequired();
                entity.Property(v => v.VotedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(v => new { v.UserId, v.IdeaId }).IsUnique();
                entity.HasOne(v => v.User)
                    .WithMany(u => u.Votes)
                    .HasForeignKey(v => v.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(v => v.Idea)
                    .WithMany(i => i.Votes)
                    .HasForeignKey(v => v.IdeaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            #endregion
        }
    }
}