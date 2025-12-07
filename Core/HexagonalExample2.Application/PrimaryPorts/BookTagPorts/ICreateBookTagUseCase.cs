using HexagonalExample2.Application.DtoClasses.BookTags;

namespace HexagonalExample2.Application.PrimaryPorts.BookTagPorts
{
    public interface ICreateBookTagUseCase
    {
        Task ExecuteAsync(CreateBookTagCommand command);
    }
}

