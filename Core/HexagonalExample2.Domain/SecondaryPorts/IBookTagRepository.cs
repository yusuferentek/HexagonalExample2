using HexagonalExample2.Domain.Entities;

namespace HexagonalExample2.Domain.SecondaryPorts
{
    public interface IBookTagRepository
    {
        Task<List<BookTag>> GetAllAsync();
        Task<BookTag> GetByIdAsync(int id);
        Task CreateAsync(BookTag bookTag);
        Task UpdateAsync(BookTag bookTag);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}

