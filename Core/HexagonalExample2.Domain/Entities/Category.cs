namespace HexagonalExample2.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }

        //NP
        public virtual ICollection<Book> Books { get; set; }

    }
}
