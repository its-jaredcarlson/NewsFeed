using NewsFeed.Models;
using NewsFeed.Services;

namespace NewsFeed.Services
{
    public class ArticleCreatedEvent : IEvent
    {
        public Article Article { get; }
        public ArticleCreatedEvent(Article article) => Article = article;
    }

    public class ArticleCreatedHandler : IEventHandler<ArticleCreatedEvent>
    {
        public void Handle(ArticleCreatedEvent @event)
        {
            // Example: log, send notification, etc.
            Console.WriteLine($"Article created: {@event.Article.Title}");
        }
    }
}