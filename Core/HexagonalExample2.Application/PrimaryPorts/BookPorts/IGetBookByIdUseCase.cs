using HexagonalExample2.Application.DtoClasses.Books;

namespace HexagonalExample2.Application.PrimaryPorts.BookPorts
{
    public interface IGetBookByIdUseCase
    {
        Task<GetBookByIdQueryResult> ExecuteAsync(GetBookByIdQuery query);
    }
}

