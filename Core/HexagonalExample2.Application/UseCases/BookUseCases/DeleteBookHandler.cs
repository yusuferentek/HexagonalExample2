using HexagonalExample2.Application.DtoClasses.Books;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookUseCases
{
    public class DeleteBookHandler : IRequestHandler<DeleteBookCommand, Unit>
    {
        private readonly IBookRepository _repository;

        public DeleteBookHandler(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            if (!await _repository.ExistsAsync(request.Id))
                throw new Exception($"Book with id {request.Id} not found");

            await _repository.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}

