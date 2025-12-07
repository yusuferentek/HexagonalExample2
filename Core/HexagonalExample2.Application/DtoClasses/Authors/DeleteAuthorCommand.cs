using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Authors
{
    public class DeleteAuthorCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}

