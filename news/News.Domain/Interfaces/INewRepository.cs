using news.News.Domain.Entities;

namespace news.News.Domain.Interfaces
{
    public interface INewRepository
    {
        Task<IEnumerable<New>> GetAllAsync();
        Task<New?> GetByIdAsync(int id);
        Task AddAsync(New entity);
        Task UpdateAsync(New entity);
        Task DeleteAsync(int id);
    }
}
