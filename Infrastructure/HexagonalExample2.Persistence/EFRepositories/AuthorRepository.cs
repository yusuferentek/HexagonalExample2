using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using HexagonalExample2.Persistence.EFData;
using Microsoft.EntityFrameworkCore;

namespace HexagonalExample2.Persistence.EFRepositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly MyContext _context;

        public AuthorRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Author author)
        {
            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Author>> GetAllAsync()
        {
            return await _context.Authors
                .Where(x => x.DeletedDate == null)
                .ToListAsync();
        }

        public async Task<Author> GetByIdAsync(int id)
        {
            return await _context.Authors
                .Where(x => x.Id == id && x.DeletedDate == null)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Author author)
        {
            author.UpdatedDate = DateTime.Now;
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var author = await GetByIdAsync(id);
            if (author != null)
            {
                author.DeletedDate = DateTime.Now;
                await UpdateAsync(author);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Authors
                .AnyAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}

