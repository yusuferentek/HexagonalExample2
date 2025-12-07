using HexagonalExample2.Application.DtoClasses.Books;

namespace HexagonalExample2.Application.PrimaryPorts.BookPorts
{
    public interface IDeleteBookUseCase
    {
        Task ExecuteAsync(DeleteBookCommand command);
    }
}

