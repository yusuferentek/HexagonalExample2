using HexagonalExample2.Application.DtoClasses.BookTags;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookTagUseCases
{
    public class DeleteBookTagHandler : IRequestHandler<DeleteBookTagCommand, Unit>
    {
        private readonly IBookTagRepository _repository;

        public DeleteBookTagHandler(IBookTagRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DeleteBookTagCommand request, CancellationToken cancellationToken)
        {
            if (!await _repository.ExistsAsync(request.Id))
                throw new Exception($"BookTag with id {request.Id} not found");

            await _repository.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}

