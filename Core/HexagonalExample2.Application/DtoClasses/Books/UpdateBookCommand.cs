using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Books
{
    public class UpdateBookCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int? CategoryId { get; set; }
    }
}

