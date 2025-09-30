using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace NewsFeed.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        // Foreign key to Feed
        [Required]
        public int FeedId { get; set; }

        // Navigation to the Feed
        public Feed? Feed { get; set; } = null;

        // Foreign key to the Identity user who subscribed
        [Required]
        public string UserId { get; set; } = string.Empty;

        // Optional navigation to the Identity user
        public IdentityUser? User { get; set; }

        // When the subscription was created
        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
    }
}
