namespace news.News.Application.DTOs
{
    public class CreateNewsRequest
    {
        public string Title { get; set; } = default!;
        public string Content { get; set; } = default!;
        public string? Hashtags { get; set; }
        public IFormFile? Image { get; set; }
    }
}
