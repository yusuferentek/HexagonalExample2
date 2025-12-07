using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Tags
{
    public class UpdateTagCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}

