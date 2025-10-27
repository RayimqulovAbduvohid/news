using Microsoft.EntityFrameworkCore;
using news.News.Domain.Entities;
using news.News.Domain.Interfaces;

namespace news.News.Infrastructure.Repositories
{
    public class NewsRepository : INewRepository
    {
        private readonly AppDbContext _context;

        public NewsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<New>> GetAllAsync()
        {
            return await _context.News.ToListAsync();
        }

        public async Task<New> GetByIdAsync(int id)
        {
            return await _context.News.FindAsync(id);
        }

        public async Task AddAsync(New entity)
        {
            await _context.News.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(New entity)
        {
            _context.News.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.News.FindAsync(id);
            if (item != null)
            {
                _context.News.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
