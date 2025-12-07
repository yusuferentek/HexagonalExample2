using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using HexagonalExample2.Persistence.EFData;
using Microsoft.EntityFrameworkCore;

namespace HexagonalExample2.Persistence.EFRepositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly MyContext _context;

        public CategoryRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .Where(x => x.DeletedDate == null)
                .ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Where(x => x.Id == id && x.DeletedDate == null)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            category.UpdatedDate = DateTime.Now;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await GetByIdAsync(id);
            if (category != null)
            {
                category.DeletedDate = DateTime.Now;
                await UpdateAsync(category);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Categories
                .AnyAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}

