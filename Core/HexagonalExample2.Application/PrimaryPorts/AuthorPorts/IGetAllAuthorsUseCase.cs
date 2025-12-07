using HexagonalExample2.Application.DtoClasses.Authors;

namespace HexagonalExample2.Application.PrimaryPorts.AuthorPorts
{
    public interface IGetAllAuthorsUseCase
    {
        Task<List<GetAllAuthorsQueryResult>> ExecuteAsync(GetAllAuthorsQuery query);
    }
}

