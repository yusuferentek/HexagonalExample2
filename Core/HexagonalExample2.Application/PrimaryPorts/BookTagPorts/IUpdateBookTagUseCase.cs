using HexagonalExample2.Application.DtoClasses.BookTags;

namespace HexagonalExample2.Application.PrimaryPorts.BookTagPorts
{
    public interface IUpdateBookTagUseCase
    {
        Task ExecuteAsync(UpdateBookTagCommand command);
    }
}

