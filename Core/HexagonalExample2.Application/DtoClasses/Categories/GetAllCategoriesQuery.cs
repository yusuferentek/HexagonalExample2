using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Categories
{
    public class GetAllCategoriesQuery : IRequest<List<GetAllCategoriesQueryResult>>
    {
    }

    public class GetAllCategoriesQueryResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

