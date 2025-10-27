namespace news.News.Domain.Entities
{
    public class New
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string? Hashtags { get; set; }
        public string? ImageUrl { get; set; }
        public long ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
