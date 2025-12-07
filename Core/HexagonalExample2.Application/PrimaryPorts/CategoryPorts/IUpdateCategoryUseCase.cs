using HexagonalExample2.Application.DtoClasses.Categories;

namespace HexagonalExample2.Application.PrimaryPorts.CategoryPorts
{
    public interface IUpdateCategoryUseCase
    {
        Task ExecuteAsync(UpdateCategoryCommand command);
    }
}

