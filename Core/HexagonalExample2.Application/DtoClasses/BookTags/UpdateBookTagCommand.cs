using MediatR;

namespace HexagonalExample2.Application.DtoClasses.BookTags
{
    public class UpdateBookTagCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int TagId { get; set; }
    }
}

