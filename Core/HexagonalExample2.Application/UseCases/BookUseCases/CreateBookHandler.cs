using HexagonalExample2.Application.DtoClasses.Books;
using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookUseCases
{
    public class CreateBookHandler : IRequestHandler<CreateBookCommand, Unit>
    {
        private readonly IBookRepository _repository;

        public CreateBookHandler(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            Book book = new Book()
            {
                Title = request.Title,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId,
                CreatedDate = DateTime.Now
            };
           
            await _repository.CreateAsync(book);
            return Unit.Value;
        }
    }
}

