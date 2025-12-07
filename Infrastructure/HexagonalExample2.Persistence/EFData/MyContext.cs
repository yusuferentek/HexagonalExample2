using HexagonalExample2.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HexagonalExample2.Persistence.EFData
{
    //Dikkat ediniz burada Core tarafı hala EF'ten habersiz...EF, Core'dan haberdardır...
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<BookTag> BookTags { get; set; }
    }
}

