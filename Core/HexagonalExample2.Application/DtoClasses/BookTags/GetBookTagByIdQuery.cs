using MediatR;

namespace HexagonalExample2.Application.DtoClasses.BookTags
{
    public class GetBookTagByIdQuery : IRequest<GetBookTagByIdQueryResult>
    {
        public int Id { get; set; }
    }

    public class GetBookTagByIdQueryResult
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string? BookTitle { get; set; }
        public int TagId { get; set; }
        public string? TagName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}

