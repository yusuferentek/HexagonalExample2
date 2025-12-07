using HexagonalExample2.Application.DtoClasses.Categories;

namespace HexagonalExample2.Application.PrimaryPorts.CategoryPorts
{
    public interface IGetCategoryByIdUseCase
    {
        Task<GetCategoryByIdQueryResult> ExecuteAsync(GetCategoryByIdQuery query);
    }
}

