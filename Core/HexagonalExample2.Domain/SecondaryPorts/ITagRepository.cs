using HexagonalExample2.Domain.Entities;

namespace HexagonalExample2.Domain.SecondaryPorts
{
    public interface ITagRepository
    {
        Task<List<Tag>> GetAllAsync();
        Task<Tag> GetByIdAsync(int id);
        Task CreateAsync(Tag tag);
        Task UpdateAsync(Tag tag);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}

