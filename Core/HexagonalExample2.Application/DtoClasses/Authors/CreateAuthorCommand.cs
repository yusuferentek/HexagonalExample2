using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Authors
{
    public class CreateAuthorCommand : IRequest<Unit>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}

