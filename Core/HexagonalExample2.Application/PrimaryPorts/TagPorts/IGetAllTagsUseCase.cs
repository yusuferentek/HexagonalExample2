using HexagonalExample2.Application.DtoClasses.Tags;

namespace HexagonalExample2.Application.PrimaryPorts.TagPorts
{
    public interface IGetAllTagsUseCase
    {
        Task<List<GetAllTagsQueryResult>> ExecuteAsync(GetAllTagsQuery query);
    }
}

