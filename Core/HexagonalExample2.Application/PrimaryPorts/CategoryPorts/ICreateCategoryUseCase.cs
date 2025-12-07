using HexagonalExample2.Application.DtoClasses.Categories;

namespace HexagonalExample2.Application.PrimaryPorts.CategoryPorts
{
    public interface ICreateCategoryUseCase
    {
        Task ExecuteAsync(CreateCategoryCommand command);
    }
}

