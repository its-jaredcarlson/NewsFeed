using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsFeed.Models;

namespace NewsFeed.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Article> Articles { get; set; } = null!;
        public DbSet<Feed> Feeds { get; set; } = null!;
        public DbSet<Subscription> Subscriptions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set default value for Article.CreatedAt
            modelBuilder.Entity<Article>()
                .Property(a => a.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            // Configure Feed → Subscriptions (Restrict delete to avoid cascade path conflict)
            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.Feed)
                .WithMany(f => f.Subscriptions)
                .HasForeignKey(s => s.FeedId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Feed → Articles (Restrict delete to avoid cascade path conflict)
            modelBuilder.Entity<Article>()
                .HasOne<Feed>()
                .WithMany(f => f.Articles)
                .HasForeignKey(a => a.FeedId)
                .OnDelete(DeleteBehavior.Restrict);

            // Optional: Configure Feed → User (IdentityUser)
            modelBuilder.Entity<Feed>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Optional: Configure Subscription → User (IdentityUser)
            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
