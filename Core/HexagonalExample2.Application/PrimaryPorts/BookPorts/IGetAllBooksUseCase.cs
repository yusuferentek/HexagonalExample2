using HexagonalExample2.Application.DtoClasses.Books;

namespace HexagonalExample2.Application.PrimaryPorts.BookPorts
{
    public interface IGetAllBooksUseCase
    {
        Task<List<GetAllBooksQueryResult>> ExecuteAsync(GetAllBooksQuery query);
    }
}

