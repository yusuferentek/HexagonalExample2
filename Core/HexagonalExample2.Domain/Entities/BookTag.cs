namespace HexagonalExample2.Domain.Entities
{
    public class BookTag : BaseEntity
    {
        public int BookId { get; set; }
        public int TagId { get; set; }
        //NP
        public virtual Book Book { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
