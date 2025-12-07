using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Tags
{
    public class CreateTagCommand : IRequest<Unit>
    {
        public string Name { get; set; }
    }
}

