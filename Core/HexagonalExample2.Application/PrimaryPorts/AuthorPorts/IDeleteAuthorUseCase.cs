using HexagonalExample2.Application.DtoClasses.Authors;

namespace HexagonalExample2.Application.PrimaryPorts.AuthorPorts
{
    public interface IDeleteAuthorUseCase
    {
        Task ExecuteAsync(DeleteAuthorCommand command);
    }
}

