using HexagonalExample2.Application.DtoClasses.Categories;

namespace HexagonalExample2.Application.PrimaryPorts.CategoryPorts
{
    public interface IDeleteCategoryUseCase
    {
        Task ExecuteAsync(DeleteCategoryCommand command);
    }
}

