using HexagonalExample2.Application.DtoClasses.Books;

namespace HexagonalExample2.Application.PrimaryPorts.BookPorts
{
    public interface IUpdateBookUseCase
    {
        Task ExecuteAsync(UpdateBookCommand command);
    }
}

