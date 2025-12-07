using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Books
{
    public class DeleteBookCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}

