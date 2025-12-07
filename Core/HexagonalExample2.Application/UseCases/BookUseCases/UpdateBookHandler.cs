using HexagonalExample2.Application.DtoClasses.Books;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookUseCases
{
    public class UpdateBookHandler : IRequestHandler<UpdateBookCommand, Unit>
    {
        private readonly IBookRepository _repository;

        public UpdateBookHandler(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetByIdAsync(request.Id);
            if (book == null)
                throw new Exception($"Book with id {request.Id} not found");

            book.Title = request.Title;
            book.AuthorId = request.AuthorId;
            book.CategoryId = request.CategoryId;

            await _repository.UpdateAsync(book);
            return Unit.Value;
        }
    }
}

