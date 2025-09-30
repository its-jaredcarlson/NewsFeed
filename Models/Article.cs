public class Article
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public string? Author { get; set; }
    public DateTime CreatedAt { get; set; }
    public int FeedId { get; set; }
}