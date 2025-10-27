using Microsoft.EntityFrameworkCore;
using news.News.Domain.Entities;

namespace news.News.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        public DbSet<New> News { get; set; }
    }
}
