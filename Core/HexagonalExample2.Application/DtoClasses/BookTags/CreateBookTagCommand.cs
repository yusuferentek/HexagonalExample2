using MediatR;

namespace HexagonalExample2.Application.DtoClasses.BookTags
{
    public class CreateBookTagCommand : IRequest<Unit>
    {
        public int BookId { get; set; }
        public int TagId { get; set; }
    }
}

