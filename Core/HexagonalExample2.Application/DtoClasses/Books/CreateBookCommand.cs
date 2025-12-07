using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Books
{
    public class CreateBookCommand : IRequest<Unit>
    {
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int? CategoryId { get; set; }
    }
}

