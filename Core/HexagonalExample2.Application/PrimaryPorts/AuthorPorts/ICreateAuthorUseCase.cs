using HexagonalExample2.Application.DtoClasses.Authors;

namespace HexagonalExample2.Application.PrimaryPorts.AuthorPorts
{
    public interface ICreateAuthorUseCase
    {
        Task ExecuteAsync(CreateAuthorCommand command);
    }
}

