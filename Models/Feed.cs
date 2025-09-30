using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace NewsFeed.Models
{
    public class Feed
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        // Foreign key to Identity User (owner)
        [Required]
        public string UserId { get; set; } = string.Empty;

        // Optional navigation property to the Identity user who owns this feed
        public IdentityUser? User { get; set; }

        // Navigation property for subscriptions
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

        // Navigation property for articles in this feed
        public ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}
