using HexagonalExample2.Application.DtoClasses.Tags;

namespace HexagonalExample2.Application.PrimaryPorts.TagPorts
{
    public interface ICreateTagUseCase
    {
        Task ExecuteAsync(CreateTagCommand command);
    }
}

