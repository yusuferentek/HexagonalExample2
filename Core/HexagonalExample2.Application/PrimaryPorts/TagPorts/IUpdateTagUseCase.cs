using HexagonalExample2.Application.DtoClasses.Tags;

namespace HexagonalExample2.Application.PrimaryPorts.TagPorts
{
    public interface IUpdateTagUseCase
    {
        Task ExecuteAsync(UpdateTagCommand command);
    }
}

