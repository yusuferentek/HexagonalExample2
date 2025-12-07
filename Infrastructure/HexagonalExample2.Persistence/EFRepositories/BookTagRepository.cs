using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using HexagonalExample2.Persistence.EFData;
using Microsoft.EntityFrameworkCore;

namespace HexagonalExample2.Persistence.EFRepositories
{
    public class BookTagRepository : IBookTagRepository
    {
        private readonly MyContext _context;

        public BookTagRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(BookTag bookTag)
        {
            await _context.BookTags.AddAsync(bookTag);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BookTag>> GetAllAsync()
        {
            return await _context.BookTags
                .Where(x => x.DeletedDate == null)
                .Include(x => x.Book)
                .Include(x => x.Tag)
                .ToListAsync();
        }

        public async Task<BookTag> GetByIdAsync(int id)
        {
            return await _context.BookTags
                .Where(x => x.Id == id && x.DeletedDate == null)
                .Include(x => x.Book)
                .Include(x => x.Tag)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(BookTag bookTag)
        {
            bookTag.UpdatedDate = DateTime.Now;
            _context.BookTags.Update(bookTag);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var bookTag = await GetByIdAsync(id);
            if (bookTag != null)
            {
                bookTag.DeletedDate = DateTime.Now;
                await UpdateAsync(bookTag);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.BookTags
                .AnyAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}

