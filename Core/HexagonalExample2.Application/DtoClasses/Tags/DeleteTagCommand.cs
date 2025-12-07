using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Tags
{
    public class DeleteTagCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}

