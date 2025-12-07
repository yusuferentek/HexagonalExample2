using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using HexagonalExample2.Persistence.EFData;
using Microsoft.EntityFrameworkCore;

namespace HexagonalExample2.Persistence.EFRepositories
{
    public class TagRepository : ITagRepository
    {
        private readonly MyContext _context;

        public TagRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Tag tag)
        {
            await _context.Tags.AddAsync(tag);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Tag>> GetAllAsync()
        {
            return await _context.Tags
                .Where(x => x.DeletedDate == null)
                .ToListAsync();
        }

        public async Task<Tag> GetByIdAsync(int id)
        {
            return await _context.Tags
                .Where(x => x.Id == id && x.DeletedDate == null)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Tag tag)
        {
            tag.UpdatedDate = DateTime.Now;
            _context.Tags.Update(tag);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tag = await GetByIdAsync(id);
            if (tag != null)
            {
                tag.DeletedDate = DateTime.Now;
                await UpdateAsync(tag);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Tags
                .AnyAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}

