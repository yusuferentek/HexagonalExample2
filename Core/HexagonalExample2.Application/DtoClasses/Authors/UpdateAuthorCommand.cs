using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Authors
{
    public class UpdateAuthorCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}

