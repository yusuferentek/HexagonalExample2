using MediatR;

namespace HexagonalExample2.Application.DtoClasses.BookTags
{
    public class DeleteBookTagCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}

