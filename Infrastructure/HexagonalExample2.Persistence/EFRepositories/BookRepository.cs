using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using HexagonalExample2.Persistence.EFData;
using Microsoft.EntityFrameworkCore;

namespace HexagonalExample2.Persistence.EFRepositories
{
    public class BookRepository : IBookRepository
    {
        private readonly MyContext _context;

        public BookRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _context.Books
                .Where(x => x.DeletedDate == null)
                .Include(x => x.Author)
                .Include(x => x.Category)
                .ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _context.Books
                .Where(x => x.Id == id && x.DeletedDate == null)
                .Include(x => x.Author)
                .Include(x => x.Category)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            book.UpdatedDate = DateTime.Now;
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await GetByIdAsync(id);
            if (book != null)
            {
                book.DeletedDate = DateTime.Now;
                await UpdateAsync(book);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Books
                .AnyAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}

