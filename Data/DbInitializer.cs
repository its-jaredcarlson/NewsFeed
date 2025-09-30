using NewsFeed.Models;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace NewsFeed.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            // Phonetic alphabet
            var phonetic = new[] {
                "alpha", "bravo", "charlie", "delta", "echo", "foxtrot", "golf", "hotel", "india", "juliett", "kilo", "lima", "mike", "november", "oscar", "papa", "quebec", "romeo", "sierra", "tango", "uniform", "victor", "whiskey", "xray", "yankee", "zulu"
            };

            // Create test users explicitly to avoid expression-tree conversion issues
            var testUsers = new List<IdentityUser>();
            foreach (var p in phonetic)
            {
                testUsers.Add(new IdentityUser { UserName = $"{p}", Email = $"{p}@test.com", EmailConfirmed = true });
            }

            foreach (var user in testUsers)
            {
                if (!context.Users.Any(u => u.UserName == user.UserName))
                {
                    userManager?.CreateAsync(user, "Test123!").Wait();
                }
            }
            context.SaveChanges();

            // Get all users (materialize users first to avoid EF expression translation issues)
            var users = context.Users
                .AsEnumerable()
                .Where(u =>
                {
                    var un = u.UserName;
                    if (string.IsNullOrEmpty(un)) return false;
                    var prefix = un.Split('@')[0];
                    return phonetic.Contains(prefix);
                })
                .ToList();

            // Seed Feeds (3-5 per user)
            if (!context.Feeds.Any())
            {
                var feeds = new List<Feed>();
                var rnd = new System.Random(42);
                foreach (var user in users)
                {
                    int feedCount = rnd.Next(3, 6);
                    for (int i = 1; i <= feedCount; i++)
                    {
                        var username = user.UserName ?? "unknown";
                        var prefix = username.Split('@')[0];

                        feeds.Add(new Feed
                        {
                            Title = $"{prefix.Capitalize()} Feed {i}",
                            Description = $"Feed {i} by {username}",
                            UserId = user.Id
                        });
                    }
                }
                context.Feeds.AddRange(feeds);
                context.SaveChanges();
            }

            // Seed Articles (6-12 per feed, 3-5 paragraphs of lorem ipsum per article)
            if (!context.Articles.Any())
            {
                var feeds = context.Feeds.ToList();
                var articles = new List<Article>();
                var rnd = new System.Random(99);
                string[] loremParagraphs = new[] {
                    "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed non risus.",
                    "Suspendisse lectus tortor, dignissim sit amet, adipiscing nec, ultricies sed, dolor.",
                    "Cras elementum ultrices diam. Maecenas ligula massa, varius a, semper congue, euismod non, mi.",
                    "Proin porttitor, orci nec nonummy molestie, enim est eleifend mi, non fermentum diam nisl sit amet erat."
                };
                foreach (var feed in feeds)
                {
                    int articleCount = rnd.Next(6, 13); // 6-12 inclusive
                    for (int i = 1; i <= articleCount; i++)
                    {
                        int paraCount = rnd.Next(3, 6); // 3-5 inclusive
                        var content = string.Join("\n\n", loremParagraphs.OrderBy(_ => rnd.Next()).Take(paraCount));
                        articles.Add(new Article
                        {
                            Title = $"Article {i} for {feed.Title}",
                            Content = content,
                            Author = context.Users.FirstOrDefault(u => u.Id == feed.UserId)?.UserName ?? "Unknown",
                            FeedId = feed.Id
                        });
                    }
                }
                context.Articles.AddRange(articles);
                context.SaveChanges();
            }

            // Seed Subscriptions (4-12 per user, random feeds not owned by user)
            if (!context.Subscriptions.Any())
            {
                var feeds = context.Feeds.ToList();
                var subs = new List<Subscription>();
                var rnd = new System.Random(123);
                foreach (var user in users)
                {
                    var notOwnedFeeds = feeds.Where(f => f.UserId != user.Id).ToList();
                    int subCount = rnd.Next(4, 13);
                    var selectedFeeds = notOwnedFeeds.OrderBy(_ => rnd.Next()).Take(subCount).ToList();
                    foreach (var feed in selectedFeeds)
                    {
                        subs.Add(new Subscription
                        {
                            FeedId = feed.Id,
                            UserId = user.Id
                        });
                    }
                }
                context.Subscriptions.AddRange(subs);
                context.SaveChanges();
            }
        }
    }

    // Helper extension for capitalizing
    public static class StringExtensions
    {
        public static string Capitalize(this string s)
        {
            if (string.IsNullOrEmpty(s)) return s ?? string.Empty;
            return char.ToUpper(s[0]) + s.Substring(1);
        }
    }
}