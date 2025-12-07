namespace HexagonalExample2.Domain.Entities
{
    public class Tag : BaseEntity
    {
        public string Name { get; set; }

        //NP
        public virtual ICollection<BookTag> BookTags { get; set; }
    }
}
