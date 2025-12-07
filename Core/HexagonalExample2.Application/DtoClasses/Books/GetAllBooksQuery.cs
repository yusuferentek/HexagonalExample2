using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Books
{
    public class GetAllBooksQuery : IRequest<List<GetAllBooksQueryResult>>
    {
    }

    public class GetAllBooksQueryResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public string? AuthorSurname { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

