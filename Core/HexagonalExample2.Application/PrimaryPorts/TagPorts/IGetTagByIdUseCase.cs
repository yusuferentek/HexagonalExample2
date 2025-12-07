using HexagonalExample2.Application.DtoClasses.Tags;

namespace HexagonalExample2.Application.PrimaryPorts.TagPorts
{
    public interface IGetTagByIdUseCase
    {
        Task<GetTagByIdQueryResult> ExecuteAsync(GetTagByIdQuery query);
    }
}

