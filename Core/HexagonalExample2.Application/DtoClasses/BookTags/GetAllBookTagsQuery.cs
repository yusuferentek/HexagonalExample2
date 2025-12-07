using MediatR;

namespace HexagonalExample2.Application.DtoClasses.BookTags
{
    public class GetAllBookTagsQuery : IRequest<List<GetAllBookTagsQueryResult>>
    {
    }

    public class GetAllBookTagsQueryResult
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string? BookTitle { get; set; }
        public int TagId { get; set; }
        public string? TagName { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

