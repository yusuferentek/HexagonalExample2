using HexagonalExample2.Application.DtoClasses.Categories;

namespace HexagonalExample2.Application.PrimaryPorts.CategoryPorts
{
    public interface IGetAllCategoriesUseCase
    {
        Task<List<GetAllCategoriesQueryResult>> ExecuteAsync(GetAllCategoriesQuery query);
    }
}

