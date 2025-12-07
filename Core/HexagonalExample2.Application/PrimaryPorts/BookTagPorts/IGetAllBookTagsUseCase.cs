using HexagonalExample2.Application.DtoClasses.BookTags;

namespace HexagonalExample2.Application.PrimaryPorts.BookTagPorts
{
    public interface IGetAllBookTagsUseCase
    {
        Task<List<GetAllBookTagsQueryResult>> ExecuteAsync(GetAllBookTagsQuery query);
    }
}

