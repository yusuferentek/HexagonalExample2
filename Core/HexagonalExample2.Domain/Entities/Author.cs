namespace HexagonalExample2.Domain.Entities
{
    public class Author : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }

        //NP
        public virtual ICollection<Book> Books { get; set; }
    }
}
