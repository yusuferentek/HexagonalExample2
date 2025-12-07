using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Authors
{
    public class GetAllAuthorsQuery : IRequest<List<GetAllAuthorsQueryResult>>
    {
    }

    public class GetAllAuthorsQueryResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

