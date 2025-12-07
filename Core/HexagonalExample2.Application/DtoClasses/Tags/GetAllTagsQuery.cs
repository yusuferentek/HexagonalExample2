using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Tags
{
    public class GetAllTagsQuery : IRequest<List<GetAllTagsQueryResult>>
    {
    }

    public class GetAllTagsQueryResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

